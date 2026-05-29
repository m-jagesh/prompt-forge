/**
 * Ratings API - Star ratings (1-5) for prompts
 * Separate from voting (up/down) which has been removed
 */
import { apiClient } from './client';
import type { RatingResponse } from './types.generated';

export const ratingsApi = {
  /**
   * Get the current user's rating for a prompt
   * Returns 404 if user hasn't rated the prompt yet
   */
  getCurrentRating: async (promptId: string): Promise<RatingResponse> => {
    const response = await apiClient.get<RatingResponse>(`/prompts/${promptId}/my-rating`);
    return response.data;
  },

  /**
   * Submit or update a rating for a prompt
   * Ratings are 1-5 stars
   * Backend expects just the integer value, not an object
   */
  rate: async (promptId: string, ratingValue: number): Promise<any> => {
    const response = await apiClient.post(`/prompts/${promptId}/rate`, ratingValue);
    return response.data;
  },
};
