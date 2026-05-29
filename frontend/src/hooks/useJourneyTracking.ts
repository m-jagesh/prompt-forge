import { trackEvent, TrackEventRequest } from '@/lib/api/journeys';
import { logger } from '@core/utils/logger';
import { useMutation } from '@tanstack/react-query';
import { useEffect, useRef } from 'react';
import { useLocation } from 'react-router-dom';

/**
 * Hook for tracking user journey events
 * v1.5: User Journey Tracking (Nov 8, 2025)
 */
export const useJourneyTracking = () => {
  const location = useLocation();
  const pageStartTime = useRef<number>(Date.now());

  const trackMutation = useMutation({
    mutationFn: trackEvent,
    onError: (error) => {
      // Silently fail - don't disrupt user experience
      logger.error('Failed to track event:', error);
    },
  });

  /**
   * Track a custom event
   */
  const track = (eventType: string, action?: string, metadata?: Record<string, any>) => {
    const request: TrackEventRequest = {
      eventType,
      pagePath: location.pathname,
      action,
      metadata: metadata ? JSON.stringify(metadata) : undefined,
      referrerUrl: document.referrer || undefined,
    };

    trackMutation.mutate(request);
  };

  /**
   * Track a page view (called automatically on route change)
   */
  const trackPageView = () => {
    const request: TrackEventRequest = {
      eventType: 'page_view',
      pagePath: location.pathname,
      referrerUrl: document.referrer || undefined,
    };

    trackMutation.mutate(request);
  };

  /**
   * Track page view duration when leaving
   */
  const trackPageDuration = () => {
    const duration = Date.now() - pageStartTime.current;

    const request: TrackEventRequest = {
      eventType: 'page_view',
      pagePath: location.pathname,
      durationMs: duration,
    };

    trackMutation.mutate(request);
  };

  // Automatically track page views on route change
  useEffect(() => {
    pageStartTime.current = Date.now();
    trackPageView();

    // Track duration when leaving page
    return () => {
      trackPageDuration();
    };
  }, [location.pathname]);

  return {
    track,
    trackPageView,
    isTracking: trackMutation.isPending,
  };
};

/**
 * Helper functions for common tracking events
 */
export const trackPromptView = (promptId: number) => {
  trackEvent({
    eventType: 'prompt_view',
    pagePath: `/prompts/${promptId}`,
    action: 'view',
    metadata: JSON.stringify({ promptId }),
  });
};

export const trackPromptCopy = (promptId: number) => {
  trackEvent({
    eventType: 'prompt_copy',
    pagePath: window.location.pathname,
    action: 'copy',
    metadata: JSON.stringify({ promptId }),
  });
};

export const trackCommentCreate = (promptId: number, commentId?: number) => {
  trackEvent({
    eventType: 'comment_create',
    pagePath: window.location.pathname,
    action: 'create',
    metadata: JSON.stringify({ promptId, commentId }),
  });
};

export const trackSearch = (query: string, resultCount: number) => {
  trackEvent({
    eventType: 'search',
    pagePath: window.location.pathname,
    action: 'search',
    metadata: JSON.stringify({ query, resultCount }),
  });
};

export const trackFilterApply = (filters: Record<string, any>) => {
  trackEvent({
    eventType: 'filter_apply',
    pagePath: window.location.pathname,
    action: 'apply',
    metadata: JSON.stringify(filters),
  });
};
