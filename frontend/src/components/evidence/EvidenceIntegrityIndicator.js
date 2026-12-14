import {element,Fragment,localSignal,derive,observe,stable,reference,authState,themeState} from "../../view";

import { ShieldCheck, ShieldAlert, Loader2 } from "../../icons";
import { evidenceService } from '../../services/evidenceService';
export const EvidenceIntegrityIndicator = ({ evidenceId, checksum, compact = false, }) => {
    const [loading, setLoading] = localSignal(false);
    const [result, setResult] = localSignal(null);
    const [error, setError] = localSignal(null);
    const [showDetails, setShowDetails] = localSignal(false);
    const handleVerify = async (e) => {
        e.stopPropagation();
        try {
            setLoading(true);
            setError(null);
            const res = await evidenceService.verifyIntegrity(evidenceId);
            setResult(res);
            setShowDetails(true);
        }
        catch (err) {
            setError(err?.response?.data?.message || 'Verification failed');
            setShowDetails(true);
        }
        finally {
            setLoading(false);
        }
    };
    const truncatedHash = checksum ? `${checksum.substring(0, 8)}...${checksum.substring(checksum.length - 8)}` : 'N/A';
    if (compact) {
        return (element("button", { onClick: handleVerify, disabled: loading, title: `SHA-256: ${checksum}\nClick to verify cryptographic integrity`, className: "inline-flex items-center gap-1.5 px-2 py-0.5 rounded text-[11px] font-mono bg-blue-950/60 text-blue-300 border border-blue-500/30 hover:bg-blue-900/50 transition-colors" },
            loading ? (element(Loader2, { className: "w-3 h-3 animate-spin text-blue-400" })) : (element(ShieldCheck, { className: "w-3 h-3 text-blue-400" })),
            element("span", null, truncatedHash)));
    }
    return (element("div", { className: "relative inline-block" },
        element("button", { onClick: handleVerify, disabled: loading, className: `inline-flex items-center gap-2 px-3 py-1.5 rounded-lg text-xs font-semibold border transition-all ${result?.integrityValid
                ? 'bg-emerald-950/40 text-emerald-300 border-emerald-500/40 hover:bg-emerald-900/50'
                : result?.integrityValid === false
                    ? 'bg-red-950/40 text-red-300 border-red-500/40 hover:bg-red-900/50'
                    : 'bg-navy-900/80 text-blue-300 border-blue-500/30 hover:bg-navy-800'}` },
            loading ? (element(Loader2, { className: "w-3.5 h-3.5 animate-spin text-blue-400" })) : result?.integrityValid ? (element(ShieldCheck, { className: "w-3.5 h-3.5 text-emerald-400" })) : result?.integrityValid === false ? (element(ShieldAlert, { className: "w-3.5 h-3.5 text-red-400" })) : (element(ShieldCheck, { className: "w-3.5 h-3.5 text-blue-400" })),
            element("span", null, result?.integrityValid ? 'Cryptographically Verified' : 'Verify SHA-256 Integrity')),
        showDetails && (element("div", { onClick: (e) => e.stopPropagation(), className: "absolute z-30 mt-2 right-0 w-80 p-3.5 rounded-xl bg-navy-900/95 border border-navy-700 shadow-2xl backdrop-blur-md text-xs text-slate-200" },
            element("div", { className: "flex items-center justify-between pb-2 mb-2 border-b border-navy-800 font-semibold" },
                element("span", { className: "text-blue-300 flex items-center gap-1.5" },
                    element(ShieldCheck, { className: "w-4 h-4 text-blue-400" }),
                    " SHA-256 Checksum Audit"),
                element("button", { onClick: () => setShowDetails(false), className: "text-slate-400 hover:text-white" }, "\u2715")),
            result ? (element("div", { className: "space-y-2 font-mono text-[11px]" },
                element("div", null,
                    element("span", { className: "text-slate-400 block text-[10px] font-sans" }, "Stored Fingerprint:"),
                    element("span", { className: "text-blue-200 break-all" }, result.storedChecksum)),
                element("div", null,
                    element("span", { className: "text-slate-400 block text-[10px] font-sans" }, "Calculated File Hash:"),
                    element("span", { className: "text-emerald-300 break-all" }, result.calculatedChecksum)),
                element("div", { className: `p-2 rounded font-sans text-xs ${result.integrityValid
                        ? 'bg-emerald-900/30 text-emerald-300 border border-emerald-500/30'
                        : 'bg-red-900/30 text-red-300 border border-red-500/30'}` }, result.statusMessage))) : error ? (element("div", { className: "text-red-400" }, error)) : null))));
};
