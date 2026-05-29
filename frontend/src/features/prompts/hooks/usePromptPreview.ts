import { PREVIEW_CONSTRAINTS } from '@/lib/preview-constraints';
import type { CreatePromptFormData } from '@core/validation/schemas';
import { useCallback, useState } from 'react';

/**
 * Preview validation error type
 */
export interface PreviewValidationError {
  field: keyof CreatePromptFormData;
  message: string;
}

/**
 * Preview state management hook
 * 
 * Manages the state for prompt preview mode, including:
 * - Preview mode toggle
 * - Validation errors
 * - Performance tracking
 * 
 * Satisfies constraints:
 * - VR-104: State preservation (preserves form data in parent component)
 * - VR-105: Pre-render validation (validates before showing preview)
 * - VR-107: Session-scoped cache only (uses React state - ephemeral)
 * - VR-111: Structured logging (performance tracking for monitoring)
 */
export const usePromptPreview = () => {
  const [isPreviewMode, setIsPreviewMode] = useState(false);
  const [validationErrors, setValidationErrors] = useState<PreviewValidationError[]>([]);
  const [lastRenderTime, setLastRenderTime] = useState<number | null>(null);

  /**
   * Enter preview mode with validation
   * 
   * @param formData - Current form data to validate and preview
   * @param validationFn - Validation function (typically from react-hook-form)
   * @returns true if preview mode was entered, false if validation failed
   */
  const enterPreview = useCallback(
    async (
      formData: CreatePromptFormData,
      validationFn: () => Promise<boolean>
    ): Promise<boolean> => {
      const startTime = performance.now();

      try {
        // VR-105: Validate before rendering preview
        if (PREVIEW_CONSTRAINTS.data.validate_before_render) {
          const isValid = await validationFn();

          if (!isValid) {
            // VR-112: Log validation errors for debugging
            if (PREVIEW_CONSTRAINTS.operational.log_validation_errors) {
              console.debug('[Preview] Validation failed - cannot enter preview mode', {
                timestamp: new Date().toISOString(),
                formData: {
                  // VR-113: No secrets in output - only log safe metadata
                  hasTitle: !!formData.title,
                  hasDescription: !!formData.description,
                  hasPromptText: !!formData.promptText,
                  promptTextLength: formData.promptText?.length || 0,
                  tagsCount: formData.useCaseTags?.length || 0,
                },
              });
            }
            return false;
          }
        }

        const renderTime = performance.now() - startTime;
        setLastRenderTime(renderTime);

        // VR-111: Structured logging for performance monitoring
        if (PREVIEW_CONSTRAINTS.operational.structured_logging) {
          console.info('[Preview] Entering preview mode', {
            timestamp: new Date().toISOString(),
            renderTimeMs: renderTime,
            withinSLA: renderTime <= PREVIEW_CONSTRAINTS.functional.max_render_time_ms,
            slaMs: PREVIEW_CONSTRAINTS.functional.max_render_time_ms,
          });
        }

        // VR-104: Enter preview mode (form data preserved in parent component)
        setIsPreviewMode(true);
        setValidationErrors([]);
        return true;
      } catch (error) {
        // VR-112: Log validation errors
        if (PREVIEW_CONSTRAINTS.operational.log_validation_errors) {
          console.error('[Preview] Error entering preview mode', {
            timestamp: new Date().toISOString(),
            error: error instanceof Error ? error.message : 'Unknown error',
          });
        }
        return false;
      }
    },
    []
  );

  /**
   * Exit preview mode and return to edit mode
   * 
   * VR-104: Preserves unsaved changes (form state managed by parent)
   */
  const exitPreview = useCallback(() => {
    if (PREVIEW_CONSTRAINTS.operational.structured_logging) {
      console.info('[Preview] Exiting preview mode', {
        timestamp: new Date().toISOString(),
        lastRenderTimeMs: lastRenderTime,
      });
    }

    setIsPreviewMode(false);
    setValidationErrors([]);
  }, [lastRenderTime]);

  /**
   * Toggle between preview and edit modes
   * 
   * @param formData - Current form data
   * @param validationFn - Validation function
   */
  const togglePreview = useCallback(
    async (formData: CreatePromptFormData, validationFn: () => Promise<boolean>) => {
      if (isPreviewMode) {
        exitPreview();
      } else {
        await enterPreview(formData, validationFn);
      }
    },
    [isPreviewMode, enterPreview, exitPreview]
  );

  return {
    /**
     * Current preview mode state
     */
    isPreviewMode,

    /**
     * Validation errors (if any)
     */
    validationErrors,

    /**
     * Last render time in milliseconds (for performance monitoring)
     */
    lastRenderTime,

    /**
     * Enter preview mode
     */
    enterPreview,

    /**
     * Exit preview mode and return to edit
     */
    exitPreview,

    /**
     * Toggle between preview and edit modes
     */
    togglePreview,

    /**
     * Check if last render was within SLA
     */
    isWithinSLA:
      lastRenderTime !== null
        ? lastRenderTime <= PREVIEW_CONSTRAINTS.functional.max_render_time_ms
        : true,
  };
};

/**
 * Hook return type for external use
 */
export type UsePromptPreviewResult = ReturnType<typeof usePromptPreview>;
