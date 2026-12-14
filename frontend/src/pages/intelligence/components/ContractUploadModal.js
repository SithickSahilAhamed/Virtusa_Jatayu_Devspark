import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../../view";

import { X, Upload, CheckCircle, AlertTriangle, FileText, Sparkles, Cpu, FileCheck } from "../../../icons";
import { intelligenceService } from '../../../services/intelligenceService';
import {aiServiceClient} from '../../../services/api';
const DEMO_PRESETS = [
    {
        label: '📑 Smart City Fiber & Trenching BOQ (Schedule A)',
        title: 'Smart City Fiber Backbone & Underground Ducting BOQ Schedule',
        contractType: 'OPTICAL_FIBER',
        totalValue: 35000000,
        text: `CONTRACT TENDER SPECIFICATION & BOQ SCHEDULE A
Project: Smart City Optical Fiber & Underground Ducting
Employer: Karnataka Urban Infrastructure Corp • Prime Contractor: Apex Infra Utilities Ltd
Clause 1.1 — Trench Depth: Optical conduit trenching along municipal corridors must maintain a minimum continuous depth of 1.20 meters below curb datum (tolerance: ± 0.05m).
Clause 2.3 — Warning Ribbon: 100mm retroreflective caution warning tape must be installed 300mm above conduit prior to secondary backfilling.
Clause 3.1 — Bedding Layer: 100mm uniform screened river sand bedding cushion required under all HDPE ducts. Zero stone aggregate >2mm permitted.
Clause 4.2 — Backfill Compaction: Earth backfilling must be compacted in 150mm lifts achieving >= 95% Modified Proctor Density.
Clause 5.4 — Carriageway Reinstatement: Pavement trench cut flushness must meet IRC:SP:84 within ±3.0mm surface depression tolerance.`,
    },
    {
        label: '🛣️ Municipal Arterial Road Resurfacing Spec (IRC:SP:84)',
        title: 'Arterial Road Corridor Pavement Resurfacing & Drainage Spec',
        contractType: 'ROAD_WORKS',
        totalValue: 42000000,
        text: `MUNICIPAL HIGHWAY & ARTERIAL ROAD ENGINEERING SPECIFICATION
Technical Spec Code: IRC:SP:84-2019 • Urban Arterial Pavement Resurfacing
Section 500 — Dense Bituminous Macadam (DBM): 50mm compacted wearing course layer with straight-edge depression tolerance <= 3.0mm.
Section 300 — Sub-base Compaction: Granular sub-base layer compaction to achieve 98% Proctor Dry Density verified by nuclear gauge.
Section 100 — Storm-water Inlets: Catch basin grates flush with pavement grade level (tolerance: ± 2mm).`,
    },
    {
        label: '⚡ High-Tension Utility Power Spine Contract',
        title: 'Underground High-Tension Power Ducting & Feeder Contract',
        contractType: 'ELECTRICAL_GRID',
        totalValue: 58000000,
        text: `ELECTRICAL UTILITY INFRASTRUCTURE WORK ORDER
High-Tension 11kV Underground Power Ducting & Encasement
Specification 12.1 — Trench Clearance: Minimum 1.50m vertical depth from carriageway grade with concrete encasement.
Specification 14.3 — Thermal Sand Bedding: Thermal resistivity sand backfill (120mm) surrounding power conduits.
Specification 18.2 — Red Warning Tiles: Heavy-duty precast concrete cable protection covers positioned 250mm above conduits.`,
    },
];
export const ContractUploadModal = ({ isOpen, onClose, onSuccess, projectId, projectName, }) => {
    const [title, setTitle] = localSignal('Smart City Fiber Backbone & Underground Ducting BOQ Schedule');
    const [contractType, setContractType] = localSignal('OPTICAL_FIBER');
    const [totalValue, setTotalValue] = localSignal(35000000);
    const [startDate, setStartDate] = localSignal(new Date().toISOString().split('T')[0]);
    const [endDate, setEndDate] = localSignal(new Date(Date.now() + 180 * 86400000).toISOString().split('T')[0]);
    const [description, setDescription] = localSignal(DEMO_PRESETS[0].text);
    const [file, setFile] = localSignal(null);
    // Preprocessing states
    const [isPreprocessing, setIsPreprocessing] = localSignal(false);
    const [preprocessingStep, setPreprocessingStep] = localSignal(0);
    const [extractedRequirements, setExtractedRequirements] = localSignal([]);
    const [detectedStandards,setDetectedStandards]=localSignal([]);
    const requestSerial=reference(0),pending=reference(null);
    const [isSubmitting, setIsSubmitting] = localSignal(false);
    const [error, setError] = localSignal(null);
    // Run initial extraction on mount/preset
    observe(() => {
        if (isOpen && description) {
            handlePreprocessDocument(file ? file.name : 'contract_spec.txt', description);
        }
    }, [isOpen]);
    if (!isOpen)
        return null;
    // Preprocessing engine
    const handlePreprocessDocument=async(docName,text,sourceFile=null)=>{
        const seq=++requestSerial.current;
        setIsPreprocessing(true);setError(null);setPreprocessingStep(1);
        try{
            const form=new FormData();
            form.append('file',sourceFile||new File([text],docName,{type:'text/plain'}));
            setPreprocessingStep(2);
            const {data}=await aiServiceClient.post('/api/v1/intelligence/extract-contract-requirements',form,{timeout:30000});
            if(seq!==requestSerial.current)return;
            setPreprocessingStep(3);
            setExtractedRequirements(data.requirements.map((r,i)=>({...r,requirementCode:r.requirement_code||String(i+1),requiredValue:r.required_value,measurementUnit:r.measurement_unit,permittedTolerance:r.permitted_tolerance})));
            setDetectedStandards(data.detected_standards||[]);
        }catch(err){if(seq===requestSerial.current){setError(err.message);setExtractedRequirements([]);}}
        finally{if(seq===requestSerial.current)setIsPreprocessing(false);}
    };
    // Handle Preset Selection
    const handleSelectPreset = (preset) => {
        setTitle(preset.title);
        setContractType(preset.contractType);
        setTotalValue(preset.totalValue);
        setDescription(preset.text);
        setFile(null);
        handlePreprocessDocument(preset.title + '.txt', preset.text);
    };
    // Handle File Input Selection
    const handleFileChange = (selectedFile) => {
        if (!selectedFile)
            return;
        setFile(selectedFile);
        setTitle(selectedFile.name.replace(/\.[^/.]+$/, '').replace(/[_-]/g, ' ') + ' Schedule');
        handlePreprocessDocument(selectedFile.name,'',selectedFile);
        if(selectedFile.type.startsWith('text/'))selectedFile.text().then(t=>setDescription(t.slice(0,3000)));
        else setDescription('');
    };
    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!title.trim()) {
            setError('Contract title is required');
            return;
        }
        setIsSubmitting(true);
        setError(null);
        try {
        const fields={
                    projectId,
                    title,
                    contractType,
                    totalValue: Number(totalValue),
                    startDate: startDate || undefined,
                    endDate: endDate || undefined,
                    description: description || undefined,
        };
        const signature=JSON.stringify(fields);
        if(pending.current?.signature!==signature){
            const created=await intelligenceService.createContract(fields);
            pending.current={id:created.id,signature};
        }
        await intelligenceService.uploadContractDocument(pending.current.id,file||new File([description],'specification.txt',{type:'text/plain'}),title);
        pending.current=null;
            onSuccess();
            onClose();
        }
        catch (err) {
            setError(err?.response?.data?.message || err?.message || 'Failed to register contract and extract requirements');
        }
        finally {
            setIsSubmitting(false);
        }
    };
    return (element("div", { className: "fixed inset-0 z-50 flex items-center justify-center bg-navy-950/70 backdrop-blur-xs p-4 overflow-y-auto" },
        element("div", { className: "bg-white border border-surface-border rounded-2xl max-w-2xl w-full max-h-[92vh] overflow-y-auto shadow-2xl my-auto animate-in fade-in zoom-in-95 duration-200" },
            element("div", { className: "flex items-center justify-between p-5 border-b border-surface-border bg-gradient-to-r from-slate-50 via-white to-blue-50/40 sticky top-0 z-10" },
                element("div", { className: "flex items-center gap-3" },
                    element("div", { className: "p-2.5 bg-blue-50 rounded-xl text-blue-600 border border-blue-200 shadow-xs" },
                        element(FileText, { className: "w-5 h-5" })),
                    element("div", null,
                        element("h3", { className: "text-base sm:text-lg font-bold text-slate-900" }, "Register Contract & BOQ Schedule"),
                        element("p", { className: "text-xs text-ink-secondary mt-0.5" },
                            "Project: ",
                            element("strong", null, projectName)))),
                element("button", { onClick: onClose, className: "p-1.5 rounded-lg text-ink-muted hover:text-ink-primary hover:bg-slate-100 transition cursor-pointer" },
                    element(X, { className: "w-5 h-5" }))),
            element("form", { onSubmit: handleSubmit, className: "p-5 space-y-4" },
                error && (element("div", { className: "p-3 bg-red-50 border border-red-200 rounded-lg flex items-center gap-2 text-xs text-red-700" },
                    element(AlertTriangle, { className: "w-4 h-4 text-red-500 shrink-0" }),
                    element("span", null, error))),
                element("div", null,
                    element("label", { className: "block text-xs font-bold text-ink-primary mb-1.5 flex items-center gap-1.5" },
                        element(Sparkles, { className: "w-3.5 h-3.5 text-blue-600" }),
                        element("span", null, "Instant Document Presets (1-Click Test)")),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-3 gap-2" }, DEMO_PRESETS.map((p, idx) => (element("button", { type: "button", key: idx, onClick: () => handleSelectPreset(p), className: `text-left p-2 rounded-lg border text-xs transition-all cursor-pointer ${title === p.title
                            ? 'bg-blue-50 border-blue-500 text-blue-900 font-bold shadow-xs'
                            : 'bg-slate-50 border-slate-200 hover:bg-slate-100 text-slate-700 font-medium'}` },
                        element("p", { className: "truncate font-semibold" }, p.label),
                        element("p", { className: "text-[10px] text-slate-500 mt-0.5 font-mono" },
                            "\u20B9 ",
                            (p.totalValue / 10000000).toFixed(1),
                            " Cr \u2022 ",
                            p.contractType.replace(/_/g, ' '))))))),
                element("div", null,
                    element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Upload Signed Contract / Technical BOQ Document (.pdf, .txt, .docx, .json)"),
                    element("div", { className: "border-2 border-dashed border-slate-300 hover:border-blue-500 rounded-xl p-4 text-center transition bg-slate-50 hover:bg-slate-100/60" },
                        element("input", { type: "file", id: "contract-doc-file", className: "hidden", accept: ".txt,.pdf,.docx,.doc,.json,.csv", onChange: (e) => handleFileChange(e.target.files?.[0] || null) }),
                        element("label", { htmlFor: "contract-doc-file", className: "cursor-pointer flex flex-col items-center gap-2" },
                            element("div", { className: "p-2 bg-blue-50 rounded-full text-blue-600 border border-blue-100" },
                                element(Upload, { className: "w-5 h-5" })),
                            element("span", { className: "text-xs text-ink-primary font-bold" }, file ? file.name : 'Choose contract file or drag & drop here'),
                            element("span", { className: "text-[11px] text-ink-secondary" }, file
                                ? `${(file.size / 1024).toFixed(1)} KB • AI Document Parser Activated`
                                : 'System parses clauses, tolerances, standards (IRC/CPWD/IS) and milestone payment gates')))),
                isPreprocessing ? (element("div", { className: "p-3.5 bg-navy-950 text-white rounded-xl space-y-2 border border-slate-800" },
                    element("div", { className: "flex items-center justify-between text-xs font-mono" },
                        element("span", { className: "flex items-center gap-2 text-blue-400 font-bold" },
                            element(Cpu, { className: "w-4 h-4 animate-spin text-blue-400" }),
                            element("span", null, "AI Preprocessor Running...")),
                        element("span", { className: "text-slate-400" },
                            "Pipeline Stage ",
                            preprocessingStep,
                            " of 3")),
                    element("div", { className: "w-full bg-slate-800 h-1.5 rounded-full overflow-hidden" },
                        element("div", { className: "bg-blue-400 h-full transition-all duration-300", style: { width: `${(preprocessingStep / 3) * 100}%` } })),
                    element("p", { className: "text-[11px] text-slate-300 font-mono" },
                        preprocessingStep === 1 && 'Scanning document tokens and segmenting contractual sections...',
                        preprocessingStep === 2 && 'Detecting engineering specifications, units (mm, m, %), and tolerances...',
                        preprocessingStep === 3 && 'Calibrating verification methods and milestone payment criteria...'))) : (
                /* Preprocessing Summary Banner */
                element("div", { className: "p-3 bg-blue-50/70 border border-blue-200/80 rounded-xl flex items-center justify-between gap-3 text-xs" },
                    element("div", { className: "flex items-center gap-2 text-blue-900 font-medium" },
                        element(CheckCircle, { className: "w-4 h-4 text-blue-600 shrink-0" }),
                        element("span", null,
                            element("strong", null, "Document Preprocessed:"),
                            " Extracted ",
                            element("strong", null,
                                extractedRequirements.length,
                                " Quality Requirements"))),
                    element("div", { className: "flex items-center gap-1.5 flex-wrap" }, detectedStandards.map((std, i) => (element("span", { key: i, className: "text-[10px] font-mono px-2 py-0.5 bg-white text-blue-800 border border-blue-200 rounded font-semibold" }, std)))))),
                element("div", { className: "space-y-3" },
                    element("div", null,
                        element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Contract Title / Work Order Name *"),
                        element("input", { type: "text", required: true, value: title, onChange: (e) => setTitle(e.target.value), placeholder: "e.g. Smart City Fiber Backbone & Underground Ducting BOQ Schedule", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary placeholder-ink-muted focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 font-medium" })),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Contract Type"),
                            element("select", { value: contractType, onChange: (e) => {
                                    const ct = e.target.value;
                                    setContractType(ct);
                                    handlePreprocessDocument(file ? file.name : 'spec.txt', description);
                                }, className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 font-medium" },
                                element("option", { value: "OPTICAL_FIBER" }, "Optical Fiber / Telecom"),
                                element("option", { value: "CIVIL_INFRASTRUCTURE" }, "Civil Infrastructure"),
                                element("option", { value: "ROAD_WORKS" }, "Road Works"),
                                element("option", { value: "WATER_SUPPLY_DRAINAGE" }, "Water Supply & Drainage"),
                                element("option", { value: "ELECTRICAL_GRID" }, "Electrical Grid"))),
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Contract Value (\u20B9)"),
                            element("input", { type: "number", min: "0", value: totalValue, onChange: (e) => setTotalValue(Number(e.target.value)), className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 font-mono font-bold" }))),
                    element("div", { className: "grid grid-cols-1 sm:grid-cols-2 gap-3" },
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Start Date"),
                            element("input", { type: "date", value: startDate, onChange: (e) => setStartDate(e.target.value), className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" })),
                        element("div", null,
                            element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Target End Date"),
                            element("input", { type: "date", value: endDate, onChange: (e) => setEndDate(e.target.value), className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-sm text-ink-primary focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" }))),
                    element("div", null,
                        element("label", { className: "block text-xs font-semibold text-ink-primary mb-1" }, "Contract Clauses & Technical Specifications Stream"),
                        element("textarea", { rows: 3, value: description, onChange: (e) => {
                                setDescription(e.target.value);
                                handlePreprocessDocument(file ? file.name : 'spec.txt', e.target.value);
                            }, placeholder: "Paste contract clauses or technical BOQ text to trigger automated requirement extraction...", className: "w-full px-3 py-2 bg-white border border-surface-border rounded-lg text-xs text-ink-primary font-mono placeholder-ink-muted focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500" }))),
                element("div", null,
                    element("div", { className: "flex items-center justify-between mb-2" },
                        element("h4", { className: "text-xs font-bold text-ink-primary flex items-center gap-1.5" },
                            element(FileCheck, { className: "w-3.5 h-3.5 text-blue-600" }),
                            element("span", null,
                                "Extracted Requirements Preview (",
                                extractedRequirements.length,
                                ")")),
                        element("span", { className: "text-[10px] text-slate-500 font-mono" }, "Will be registered in Module A")),
                    element("div", { className: "space-y-2 max-h-48 overflow-y-auto pr-1" }, extractedRequirements.map((req, i) => (element("div", { key: i, className: "p-2.5 bg-slate-50 rounded-lg border border-slate-200 text-xs flex items-start justify-between gap-2 shadow-2xs" },
                        element("div", { className: "space-y-0.5" },
                            element("div", { className: "flex items-center gap-2" },
                                element("span", { className: "text-[10px] font-mono font-bold text-blue-700 bg-blue-50 px-1.5 py-0.2 rounded border border-blue-200" }, req.requirementCode),
                                element("span", { className: "font-bold text-ink-primary text-xs" }, req.title),
                                element("span", { className: "text-[9px] font-bold px-1.5 py-0.2 rounded bg-slate-100 text-slate-700" }, req.category)),
                            element("p", { className: "text-[11px] text-slate-600 line-clamp-1" }, req.description)),
                        element("div", { className: "text-right shrink-0" },
                            element("span", { className: "text-xs font-bold font-mono text-ink-primary" },
                                req.requiredValue,
                                " ",
                                req.measurementUnit || ''),
                            element("span", { className: "block text-[10px] text-slate-400 font-mono" }, req.permittedTolerance))))))),
                element("div", { className: "pt-3 flex items-center justify-between border-t border-surface-border" },
                    element("span", { className: "text-[11px] text-slate-500 font-medium" },
                        "Integrates with ",
                        element("strong", null, "Milestone Gates"),
                        " & ",
                        element("strong", null, "Quality QA")),
                    element("div", { className: "flex gap-2" },
                        element("button", { type: "button", onClick: onClose, disabled: isSubmitting, className: "px-4 py-2 rounded-lg text-xs font-semibold text-ink-secondary hover:text-ink-primary bg-white border border-surface-border hover:bg-slate-50 transition cursor-pointer" }, "Cancel"),
                        element("button", { type: "submit", disabled: isSubmitting, className: "px-5 py-2 rounded-lg text-xs font-bold text-white bg-blue-600 hover:bg-blue-700 transition flex items-center gap-1.5 shadow-md hover:shadow-lg cursor-pointer" }, isSubmitting ? (element(Fragment, null,
                            element("div", { className: "w-3.5 h-3.5 border-2 border-white/30 border-t-white rounded-full animate-spin" }),
                            element("span", null, "Processing Extraction..."))) : (element(Fragment, null,
                            element(CheckCircle, { className: "w-4 h-4" }),
                            element("span", null, "Register & Extract Requirements"))))))))));
};
