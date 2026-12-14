# AI feasibility and gap analysis

InfraPulse-Migrated · 14 December 2026 · main `0a2aa5a` · Proposed baseline for review

[Gaps](BRD_GAP_ANALYSIS.md) · [Traceability](REQUIREMENTS_TRACEABILITY_MATRIX.md) · [SRS](SOFTWARE_REQUIREMENTS_SPECIFICATION.md) · [Screens](COMPLETE_SCREEN_INVENTORY.md) · [Permissions](ROLE_PERMISSION_MATRIX.md) · [Workflows](BUSINESS_WORKFLOW_ANALYSIS.md) · [Database](DATABASE_GAP_ANALYSIS.md) · [API](API_GAP_ANALYSIS.md) · [Backlog](IMPLEMENTATION_BACKLOG.md) · [Sprints](SPRINT_EXECUTION_PLAN.md) · [Readiness](UPDATED_PROJECT_READINESS_REPORT.md)

## Decision

Retain the Python FastAPI and OpenCV service for advisory image review. No supplied field dataset establishes accuracy for unattended approval. Neither a visual score nor model confidence can authorise payment. Any new model or parser needs independent evaluation and approval for its supported task, feature and capture method.

## Existing service and evidence

`ai-service/app/main.py` includes three routers. `backend/Vision.cs:94-148` posts images to the named Vision HTTP client and records model results in SQL. `frontend/src/services/aiVisionService.js` exposes analysis and retrieval. `backend/Quality.cs:111-169` creates assessments and compares evidence with templates. A new assessment is not guaranteed for every completion through the current Angular flow. A transaction spans the external call in Vision.cs. Use durable jobs and bounded retries outside the business transaction.


| Status | Path | Handler | Behavior and work left | Test evidence |
| --- | --- | --- | --- | --- |
| ✅ | GET /health | ai-service/app/main.py:37 | Readiness, earlier direct and proxy 200 | test_health.py, test_resilience_and_security.py, test_vision.py |
| ✅ | GET / | ai-service/app/main.py:51 | Service discovery | test_health.py, test_resilience_and_security.py |
| ✅ | POST /api/v1/inference/image-quality | ai-service/app/api/inference.py:26 | Quality thresholds. Validate with field photos | test_vision.py |
| ✅ | POST /api/v1/inference/detect | ai-service/app/api/inference.py:43 | OpenCV regions. Earlier clear/dark results 5/0. Validate classifications | Earlier live probe using test_vision.py inputs. No dedicated pytest call. |
| ✅ | POST /api/v1/inference/analyze | ai-service/app/api/inference.py:60 | Full inference. Benchmark calibrated data | test_resilience_and_security.py, test_vision.py |
| 🟡 | POST /api/v1/intelligence/extract-contract-requirements | ai-service/app/api/intelligence.py:16 | Text rules. Neutral input produced fabricated candidates | test_intelligence.py |
| ✅ | POST /api/v1/intelligence/compare-defects | ai-service/app/api/intelligence.py:57 | Similarity. Validate recurrence decisions | test_intelligence.py |
| ✅ | GET /api/v1/intelligence/health | ai-service/app/api/intelligence.py:69 | Intelligence readiness | test_intelligence.py |
| ✅ | GET /api/v1/models | ai-service/app/api/models.py:8 | Model metadata | test_vision.py |
| ✅ | GET /api/v1/models/{model_id} | ai-service/app/api/models.py:15 | Registry lookup and unknown ID case passed | test_resilience_and_security.py, test_vision.py |

The endpoint legend refers to the earlier audit. ✅ marks a tested response path and 🟡 incomplete content fidelity. During this phase all 22 Python cases passed again. A new FastAPI TestClient probe against the tracked application returned HTTP 200 and two suggestions, pavement quality and excavation depth, for “Agenda for a team meeting. No construction requirements supplied.” Whitespace returned HTTP 400. This demonstrates wrong candidate generation. No candidate was submitted for business approval or persisted by this probe.

## Technical feasibility and boundaries

| Requirement | Actual technique | Proposed use and restriction |
|---|---|---|
| M05.2–4 | `api/intelligence.py:31-45` reads the file and decodes UTF-8 ignoring errors. `services/contract_document_extractor.py:167` inserts defaults when no match exists. `Contracts.cs:151-160` maps candidates. | Validate type, supported language and text quality. Extract page and passage offsets with document fingerprint. Abstain on blank, unrelated, unsupported or unreadable content. Review every value before activation. Treat OCR as an optional separately tested component. |
| M12–13 | `Evidence.cs:35-45,166-184` handles centre distance, metadata, digest and similarity. `EvidencePage.js:663-667` has orientation fallback values. | Capture available observations with timestamps and uncertainty. Missing sensors remain unknown. A perceptual match is a review cue. A digest confirms byte equality only. |
| M14.1–2 | `image_quality_service.py` handles blur, lighting and perceptual hash. `detection_service.py` uses contours, Canny and Sobel. `inference_pipeline.py` combines outputs. | Useful for screening on supported views. Test coverage, visible completeness, alignment and finish with known labels. No detected object cannot establish a pass when processing did not cover the work. |
| M14.3 | `depth_segmentation_service.py` uses image heuristics. `QualityInspectionPage.js:296` paints a CSS gradient. | Hide uncalibrated dimensions from certification. Require traceable scale or field measurement, signed lab results for density and appropriate material tests. |
| M14.4 | `Quality.cs:126` sets evidence completeness to min(100, distinct count / 3 × 100). `Milestones.cs:55-57` uses a template threshold on that field. | Store an independent decimal visual rubric score. Compare before rounding. The BRD’s 85 threshold is a business gate, not demonstrated classifier accuracy. |
| M15–16 | `DefectService.cs:55-58` may set HumanConfirmed from probable recurrence. `IntelligenceOrchestration.cs` has no identified operational caller. | Label machine matches as suggestions. Require a separately attributed human decision and preserve previous failures. Do not infer transfer rights. |
| M21–23, M27 | `Risk.cs` uses defaults and formula-driven scores. Finance uses deterministic rules. | Risk prioritisation may inform a queue. No automatic award, waiver, laboratory signature, fund custody or discretionary payout. |

## Ordered decision table

Evaluate the current complete packet. Record all failing checks and the most restrictive applicable hold. A critical safety failure remains open even if an earlier eligibility check already requires recapture.

| Condition | State and required action |
|---|---|
| Missing required view, unusable original, uncertain provenance | Evidence incomplete. Preserve original and request targeted recapture or documented site review |
| Unsupported work, failed model or insufficient confidence | Indeterminate. Retry safely or request qualified review. No fabricated score |
| Raw visual score below 85 | Review required. Identify the actual criterion. Independent reviewer distinguishes defect, capture error or model error |
| Critical failure or failed mandatory test | Rework required irrespective of qualifying score. Record defect and linked retest |
| Required test outstanding | Awaiting test. Match lot, layer, segment and signed method before progress |
| All technical controls pass, current signature absent | Awaiting independent signature |
| Raw score at least 85 and every other gate passes | One VERIFIED event on the current revision. Trigger separate handover and eligibility checks |

For the BRD example 28/30 + 27/30 + 22/25 + 14/15 gives 91/100 by adding points. Do not average percentages or multiply by confidence. Coverage weights are illustrative until approved. Test 84.99, exactly 85.00, a missing score, high score plus failed density, stale revision, repeated jobs and a corrected lab report. An exceptional external decision is recorded separately and must never be labelled as an AI pass.

## Delivery contract and proof

1. .NET creates an immutable submission revision and job ID. Send only authorised media, scope reference, approved rubric version, required views, digest and correlation ID. Authenticate the private service, restrict CORS, bound request size before decoding and redact errors.
2. Python returns model ID and version, task support, per-view usability, regions and coordinates, criterion findings, uncertainty, raw score or abstention, reason codes and processing time. .NET validates schema, hashes and revision. Do not trust a previously queued result after supersession.
3. Persist jobs with unique packet, model and rubric identity in SQL. Respond with result or explicit queue state within N04. Track retries, timeout, queue age, failed jobs and intervention. No deployed job runner was established. Keep the pilot human supervised.
4. The quality owner must define supported tasks, camera methods, GPS uncertainty, confidence threshold, appeal pathway, sample size and error limits before promotion. Split evaluation by site. Use independent labels, varied phones, lighting, weather, clean and defective cases. Report false passes among confirmed defects, false returns among compliant cases, abstentions and uncertainty per class. Any critical miss pauses expansion. Separate test fixtures from field performance.
