import { apiClient } from './client';

// ============================================================================
// TypeScript Interfaces (matching backend DTOs)
// ============================================================================

// ============= ENGAGEMENT SCORE TYPES =============

export interface EngagementScoreResponse {
  userId: string;
  engagementScore: number;
  activityLevel: string;
  promptsCount: number;
  commentsCount: number;
  votesGivenCount: number;
  bookmarksCount: number;
  daysActive: number;
  currentStreak: number;
  lastActivityDate?: string;
  calculatedAt: string;
  userEmail?: string;
  userName?: string;
}

export interface CalculateEngagementScoresRequest {
  userId?: string;
}

export interface EngagementDistributionResponse {
  distribution: Record<string, number>;
  totalUsers: number;
}

// ============= COHORT TYPES =============

export interface CohortResponse {
  cohortIdentifier: string;
  cohortStartDate: string;
  totalUsers: number;
  retentionDay1?: number;
  retentionWeek1?: number;
  retentionMonth1?: number;
  retentionMonth3?: number;
  retentionMonth6?: number;
  updatedAt: string;
}

export interface GenerateCohortRequest {
  year: number;
  month: number;
}

export interface CohortRetentionRow {
  cohortIdentifier: string;
  cohortStartDate: string;
  totalUsers: number;
  day1?: number;
  week1?: number;
  month1?: number;
  month3?: number;
  month6?: number;
}

export interface RetentionMatrixResponse {
  cohorts: CohortRetentionRow[];
}

export interface RetentionDifference {
  day1Diff?: number;
  week1Diff?: number;
  month1Diff?: number;
  month3Diff?: number;
  month6Diff?: number;
}

export interface CohortComparisonResponse {
  cohort1: CohortRetentionRow;
  cohort2: CohortRetentionRow;
  difference: RetentionDifference;
}

// ============= POWER USER TYPES =============

export interface PowerUserResponse {
  userId: string;
  tier: string;
  contributionScore: number;
  promptsCreated: number;
  votesReceived: number;
  commentsMade: number;
  badges: string[];
  achievements: string[];
  recognizedAt: string;
  updatedAt: string;
  userEmail?: string;
  userName?: string;
  rank?: number;
}

export interface IdentifyPowerUsersRequest {
  userId?: string;
}

export interface PowerUserDistributionResponse {
  distribution: Record<string, number>;
  totalPowerUsers: number;
}

export interface AddRecognitionRequest {
  badgeName: string;
}

export interface LeaderboardEntry {
  rank: number;
  userName: string;
  tier: string;
  contributionScore: number;
  promptsCreated: number;
  votesReceived: number;
  badges: string[];
}

export interface LeaderboardResponse {
  entries: LeaderboardEntry[];
  totalPowerUsers: number;
  generatedAt: string;
}

// ============================================================================
// ENGAGEMENT SCORE API METHODS
// ============================================================================

/**
 * Get all engagement scores with optional filters
 * @param activityLevel - Filter by activity level (Low, Medium, High, PowerUser)
 * @param minScore - Filter by minimum engagement score
 * @param maxScore - Filter by maximum engagement score
 * @param limit - Maximum number of results to return
 */
export async function getEngagementScores(params?: {
  activityLevel?: string;
  minScore?: number;
  maxScore?: number;
  limit?: number;
}): Promise<EngagementScoreResponse[]> {
  const queryParams = new URLSearchParams();
  if (params?.activityLevel) queryParams.append('activityLevel', params.activityLevel);
  if (params?.minScore !== undefined) queryParams.append('minScore', params.minScore.toString());
  if (params?.maxScore !== undefined) queryParams.append('maxScore', params.maxScore.toString());
  if (params?.limit) queryParams.append('limit', params.limit.toString());

  const query = queryParams.toString() ? `?${queryParams.toString()}` : '';
  const response = await apiClient.get<EngagementScoreResponse[]>(
    `/admin/insights/engagement-scores${query}`
  );
  return response.data;
}

/**
 * Get engagement score for a specific user
 * @param userId - User ID to fetch score for
 */
export async function getEngagementScore(userId: string): Promise<EngagementScoreResponse> {
  const response = await apiClient.get<EngagementScoreResponse>(
    `/admin/insights/engagement-scores/${encodeURIComponent(userId)}`
  );
  return response.data;
}

/**
 * Calculate engagement scores for all users or a specific user
 * @param request - Optional request to calculate for specific user
 */
export async function calculateEngagementScores(
  request?: CalculateEngagementScoresRequest
): Promise<{ message: string; scoresCalculated: number }> {
  const response = await apiClient.post<{ message: string; scoresCalculated: number }>(
    '/admin/insights/engagement-scores/calculate',
    request || {}
  );
  return response.data;
}

/**
 * Get engagement score distribution by activity level
 */
export async function getEngagementDistribution(): Promise<EngagementDistributionResponse> {
  const response = await apiClient.get<EngagementDistributionResponse>(
    '/admin/insights/engagement-scores/distribution'
  );
  return response.data;
}

/**
 * Get top N most engaged users
 * @param limit - Number of top users to return (default: 10)
 */
export async function getTopEngagedUsers(limit: number = 10): Promise<EngagementScoreResponse[]> {
  const response = await apiClient.get<EngagementScoreResponse[]>(
    `/admin/insights/engagement-scores/top?limit=${limit}`
  );
  return response.data;
}

// ============================================================================
// COHORT ANALYSIS API METHODS
// ============================================================================

/**
 * Get all cohorts
 */
export async function getCohorts(): Promise<CohortResponse[]> {
  const response = await apiClient.get<CohortResponse[]>('/admin/insights/cohorts');
  return response.data;
}

/**
 * Get a specific cohort by identifier (e.g., "2025-10")
 * @param cohortIdentifier - Cohort identifier (YYYY-MM format)
 */
export async function getCohort(cohortIdentifier: string): Promise<CohortResponse> {
  const response = await apiClient.get<CohortResponse>(
    `/admin/insights/cohorts/${encodeURIComponent(cohortIdentifier)}`
  );
  return response.data;
}

/**
 * Generate cohort data for a specific month
 * @param request - Request with year and month
 */
export async function generateCohort(
  request: GenerateCohortRequest
): Promise<{ message: string; cohortIdentifier: string }> {
  const response = await apiClient.post<{ message: string; cohortIdentifier: string }>(
    '/admin/insights/cohorts/generate',
    request
  );
  return response.data;
}

/**
 * Generate cohorts for all historical months
 */
export async function generateAllCohorts(): Promise<{ message: string; cohortsGenerated: number }> {
  const response = await apiClient.post<{ message: string; cohortsGenerated: number }>(
    '/admin/insights/cohorts/generate',
    {} // Empty request body triggers all cohorts generation
  );
  return response.data;
}

/**
 * Get retention matrix for heatmap visualization (last 12 months)
 */
export async function getRetentionMatrix(): Promise<RetentionMatrixResponse> {
  const response = await apiClient.get<RetentionMatrixResponse>(
    '/admin/insights/cohorts/retention-matrix'
  );
  return response.data;
}

/**
 * Compare two cohorts side-by-side
 * @param cohortId1 - First cohort identifier
 * @param cohortId2 - Second cohort identifier
 */
export async function compareCohorts(
  cohortId1: string,
  cohortId2: string
): Promise<CohortComparisonResponse> {
  const response = await apiClient.get<CohortComparisonResponse>(
    `/admin/insights/cohorts/compare?cohortId1=${encodeURIComponent(cohortId1)}&cohortId2=${encodeURIComponent(cohortId2)}`
  );
  return response.data;
}

// ============================================================================
// POWER USER API METHODS
// ============================================================================

/**
 * Get all power users with optional tier filter
 * @param tier - Filter by tier (Bronze, Silver, Gold, Platinum)
 */
export async function getPowerUsers(tier?: string): Promise<PowerUserResponse[]> {
  const query = tier ? `?tier=${encodeURIComponent(tier)}` : '';
  const response = await apiClient.get<PowerUserResponse[]>(`/admin/insights/power-users${query}`);
  return response.data;
}

/**
 * Get power user details for a specific user
 * @param userId - User ID to fetch power user data for
 */
export async function getPowerUser(userId: string): Promise<PowerUserResponse> {
  const response = await apiClient.get<PowerUserResponse>(
    `/admin/insights/power-users/${encodeURIComponent(userId)}`
  );
  return response.data;
}

/**
 * Identify power users for all users or a specific user
 * @param request - Optional request to identify specific user
 */
export async function identifyPowerUsers(
  request?: IdentifyPowerUsersRequest
): Promise<{ message: string; powerUsersIdentified: number }> {
  const response = await apiClient.post<{ message: string; powerUsersIdentified: number }>(
    '/admin/insights/power-users/identify',
    request || {}
  );
  return response.data;
}

/**
 * Get power user distribution by tier
 */
export async function getPowerUsersByTier(): Promise<PowerUserDistributionResponse> {
  const response = await apiClient.get<PowerUserDistributionResponse>(
    '/admin/insights/power-users/by-tier'
  );
  return response.data;
}

/**
 * Add recognition badge to a power user
 * @param userId - User ID to add recognition to
 * @param request - Request with badge name
 */
export async function addPowerUserRecognition(
  userId: string,
  request: AddRecognitionRequest
): Promise<PowerUserResponse> {
  const response = await apiClient.post<PowerUserResponse>(
    `/admin/insights/power-users/${encodeURIComponent(userId)}/recognition`,
    request
  );
  return response.data;
}

// ============================================================================
// PUBLIC LEADERBOARD API METHODS
// ============================================================================

/**
 * Get public leaderboard (top 100 contributors)
 * This endpoint is public and does not require authentication
 */
export async function getLeaderboard(): Promise<LeaderboardResponse> {
  const response = await apiClient.get<LeaderboardResponse>('/power-users/leaderboard');
  return response.data;
}
