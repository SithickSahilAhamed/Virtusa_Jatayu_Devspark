import { describe, it, expect, vi, beforeEach } from 'vitest';
import { evidenceService } from '../services/evidenceService';
import { backendClient } from '../services/api';
import { EvidenceDetail, EvidenceIntegrityResponse, EvidenceListResponse } from '../types/evidence';
import { getStoredEvidence, saveStoredEvidence, getAllMergedEvidence } from './data/mockEvidence';
import { analyzeImageAuthenticity, checkPixels, hammingDistance } from '../utils/imageAuthenticity';
import { EvidenceItem } from '../types';

vi.mock('../services/api', () => ({
  backendClient: {
    get: vi.fn(),
    post: vi.fn(),
    delete: vi.fn(),
  },
}));

describe('Stage 08: Photo Evidence Management Frontend Tests', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  const mockEvidence: EvidenceDetail = {
    id: 'ev-123',
    evidenceCode: 'INF-EV-2026-000001',
    projectId: 'proj-1',
    projectName: 'Smart City Fiber Grid',
    projectCode: 'INF-PRJ-001',
    workZoneId: 'zone-1',
    workZoneName: 'Sector 4 North',
    zoneCode: 'WZ-SEC4',
    assignmentId: 'assign-1',
    assignmentCode: 'INF-WA-2026-000001',
    workType: 'TRENCHING',
    workTypeDisplayName: 'Trenching & Excavation',
    vendorId: 'vend-1',
    vendorName: 'Apex Infrastructure Ltd',
    vendorCode: 'VND-001',
    uploadedById: 'user-1',
    uploadedByName: 'Vendor Lead',
    uploadedByRole: 'ROLE_VENDOR',
    evidenceCategory: 'WORK_IN_PROGRESS',
    evidenceCategoryDisplayName: 'Work In Progress',
    originalFileName: 'trench_depth_check.jpg',
    mimeType: 'image/jpeg',
    fileSize: 1048576,
    fileSizeFormatted: '1.0 MB',
    checksumSha256: 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855',
    imageWidth: 1920,
    imageHeight: 1080,
    uploadedAt: '2026-10-31T10:00:00Z',
    description: 'Trenching along main road chainage 0+150',
    latitude: 17.385044,
    longitude: 78.486671,
    processingStatus: 'READY',
    processingStatusDisplayName: 'Ready for Analysis',
    reviewStatus: 'PENDING_REVIEW',
    reviewStatusDisplayName: 'Pending Field Review',
    hasPreview: true,
    fileDownloadUrl: '/api/v1/evidence/ev-123/file',
    previewUrl: '/api/v1/evidence/ev-123/preview',
  };

  it('uploads evidence with multipart form data', async () => {
    (backendClient.post as any).mockResolvedValueOnce({
      data: { success: true, data: [mockEvidence] },
    });

    const dummyFile = new File(['dummy-image-content'], 'test.jpg', { type: 'image/jpeg' });
    const result = await evidenceService.uploadEvidence(
      'assign-1',
      [dummyFile],
      'WORK_IN_PROGRESS',
      'Site documentation test',
      undefined,
      17.385044,
      78.486671
    );

    expect(backendClient.post).toHaveBeenCalledWith(
      '/v1/work-assignments/assign-1/evidence',
      expect.any(FormData),
      expect.objectContaining({
        headers: { 'Content-Type': 'multipart/form-data' },
      })
    );
    expect(result).toHaveLength(1);
    expect(result[0].evidenceCode).toBe('INF-EV-2026-000001');
  });

  it('retrieves evidence list for assignment with category filter', async () => {
    const mockList: EvidenceListResponse = {
      evidence: [mockEvidence],
      page: 0,
      size: 20,
      totalElements: 1,
      totalPages: 1,
    };

    (backendClient.get as any).mockResolvedValueOnce({
      data: { success: true, data: mockList },
    });

    const result = await evidenceService.getAssignmentEvidence('assign-1', 'WORK_IN_PROGRESS', 0, 20);

    expect(backendClient.get).toHaveBeenCalledWith('/v1/work-assignments/assign-1/evidence', {
      params: { page: 0, size: 20, category: 'WORK_IN_PROGRESS' },
    });
    expect(result.evidence).toHaveLength(1);
  });

  it('verifies evidence SHA-256 integrity on demand', async () => {
    const mockIntegrity: EvidenceIntegrityResponse = {
      evidenceId: 'ev-123',
      evidenceCode: 'INF-EV-2026-000001',
      storedChecksum: 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855',
      calculatedChecksum: 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855',
      integrityValid: true,
      verifiedAt: '2026-10-31T10:05:00Z',
      statusMessage: 'Cryptographic SHA-256 match verified against immutable disk storage.',
    };

    (backendClient.get as any).mockResolvedValueOnce({
      data: { success: true, data: mockIntegrity },
    });

    const result = await evidenceService.verifyIntegrity('ev-123');

    expect(backendClient.get).toHaveBeenCalledWith('/v1/evidence/ev-123/integrity');
    expect(result.integrityValid).toBe(true);
    expect(result.storedChecksum).toEqual(result.calculatedChecksum);
  });

  it('submits human review decision on evidence', async () => {
    const reviewedEvidence: EvidenceDetail = {
      ...mockEvidence,
      reviewStatus: 'APPROVED',
      reviewNotes: 'Meets depth standards.',
      reviewedByName: 'Senior Inspector',
      reviewedAt: '2026-10-31T10:10:00Z',
    };

    (backendClient.post as any).mockResolvedValueOnce({
      data: { success: true, data: reviewedEvidence },
    });

    const result = await evidenceService.reviewEvidence('ev-123', 'APPROVED', 'Meets depth standards.');

    expect(backendClient.post).toHaveBeenCalledWith('/v1/evidence/ev-123/review', {
      reviewStatus: 'APPROVED',
      reviewNotes: 'Meets depth standards.',
    });
    expect(result.reviewStatus).toBe('APPROVED');
  });

  it('soft-deletes evidence with reason', async () => {
    (backendClient.delete as any).mockResolvedValueOnce({
      data: { success: true },
    });

    await evidenceService.deleteEvidence('ev-123', 'Duplicate photo submitted');

    expect(backendClient.delete).toHaveBeenCalledWith('/v1/evidence/ev-123', {
      params: { reason: 'Duplicate photo submitted' },
    });
  });

  describe('Mobile Field Capture: Real vs Fake AI Detection & Storage Replication', () => {
    it('accurately computes Hamming distance between perceptual hashes', () => {
      expect(hammingDistance('ffff', 'ffff')).toBe(0);
      expect(hammingDistance('0000', 'ffff')).toBe(16);
      expect(hammingDistance('a1b2', 'a1b3')).toBe(1);
    });

    it('does not invent confidence or infer authenticity from a filename',async()=>{
      for(const name of ['normal.jpg','fake.png']){
        const output=await analyzeImageAuthenticity('invalid',name,[]);
        expect(['UNSUPPORTED','FAILED']).toContain(output.verdict);
        expect(output).not.toHaveProperty('confidenceScore');
      }
      expect((await analyzeImageAuthenticity('', 'none',[])).verdict).toBe('UNAVAILABLE');
    });

    it('computes an advisory difference hash from measured pixels',()=>{
      const pixels=new Uint8ClampedArray(9*8*4);
      pixels[0]=255;
      const check=checkPixels(pixels,[]);
      expect(check.perceptualHash).toBe('0000000000000001');
      expect(check.verdict).toBe('PENDING');
      const duplicate=checkPixels(pixels,[{id:'other',pHash:check.perceptualHash}]);
      expect(duplicate.verdict).toBe('POSSIBLE_DUPLICATE');
      expect(duplicate.matchedId).toBe('other');
    });

    it('persists uploaded evidence in localStorage and merges with active vault items', () => {
      const testItem: EvidenceItem = {
        id: 'EVD-TEST-001',
        assignmentId: 'WA-BLR-001',
        workZoneName: 'MG Road Test Zone',
        pinCode: '560001',
        vendorName: 'Apex Infra Utilities Ltd',
        submissionDate: '2026-11-20 14:00 IST',
        evidenceType: 'WORK_IN_PROGRESS',
        verificationStatus: 'VERIFIED',
        geofenceStatus: 'VERIFIED',
        gpsAccuracyMeters: 2.5,
        duplicateStatus: 'UNIQUE',
        perceptualHash: 'c0ffee1234567890',
        imageUrl: 'https://example.com/test.jpg',
        coordinates: { lat: 12.9756, lng: 77.6066 },
        fileSize: '3.2 MB',
        deviceIntegrityStatus: 'HARDWARE_ATTESTED',
        monocularDepthEstimate: 'Verified test depth',
        physicalMeasurementStatus: 'VERIFIED_PASS',
      };

      saveStoredEvidence(testItem);

      const stored = getStoredEvidence();
      expect(stored.some(s => s.id === 'EVD-TEST-001')).toBe(true);

      const allMerged = getAllMergedEvidence();
      expect(allMerged[0].id).toBe('EVD-TEST-001');
      expect(allMerged.length).toBeGreaterThan(8);
    });
  });
});
