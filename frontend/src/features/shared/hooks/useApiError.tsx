import { logger } from '@core/utils/logger';
import { useToast } from '@shared/hooks/use-toast';
import { ToastAction } from '@shared/ui/toast';
import { useCallback } from 'react';

interface ApiError {
  response?: {
    status?: number;
    data?: {
      detail?: string;
      title?: string;
      errors?: Record<string, string[]>;
    };
  };
  message?: string;
}

interface ErrorOptions {
  title?: string;
  description?: string;
  showRetry?: boolean;
  onRetry?: () => void;
}

/**
 * Hook for handling API errors with toast notifications
 * Provides consistent error messaging across the application
 */
export function useApiError() {
  const { toast } = useToast();

  /**
   * Get user-friendly error title based on HTTP status code
   */
  const getErrorTitle = useCallback((status?: number): string => {
    if (!status) return 'Error';

    switch (status) {
      case 400:
        return 'Invalid Request';
      case 401:
        return 'Unauthorized';
      case 403:
        return 'Access Denied';
      case 404:
        return 'Not Found';
      case 409:
        return 'Conflict';
      case 422:
        return 'Validation Error';
      case 429:
        return 'Too Many Requests';
      case 500:
        return 'Server Error';
      case 502:
        return 'Bad Gateway';
      case 503:
        return 'Service Unavailable';
      case 504:
        return 'Gateway Timeout';
      default:
        return status >= 500 ? 'Server Error' : 'Error';
    }
  }, []);

  /**
   * Get user-friendly error description based on HTTP status code
   */
  const getErrorDescription = useCallback((error: ApiError): string => {
    const status = error.response?.status;
    const detail = error.response?.data?.detail;
    const title = error.response?.data?.title;

    // Use API-provided error message if available
    if (detail) return detail;
    if (title) return title;

    // Format validation errors
    if (status === 422 && error.response?.data?.errors) {
      const errors = error.response.data.errors;
      const errorMessages = Object.entries(errors)
        .map(([field, messages]) => `${field}: ${messages.join(', ')}`)
        .join('\n');
      return errorMessages || 'Please check your input and try again.';
    }

    // Default messages for common status codes
    if (!status) return error.message || 'An unexpected error occurred. Please try again.';

    switch (status) {
      case 400:
        return 'The request was invalid. Please check your input.';
      case 401:
        return 'You need to be logged in to perform this action.';
      case 403:
        return 'You do not have permission to perform this action.';
      case 404:
        return 'The requested resource was not found.';
      case 409:
        return 'This action conflicts with existing data.';
      case 422:
        return 'Please check your input and try again.';
      case 429:
        return 'Too many requests. Please wait a moment and try again.';
      case 500:
        return 'Something went wrong on our end. Please try again later.';
      case 502:
        return 'Unable to connect to the server. Please try again.';
      case 503:
        return 'Service is temporarily unavailable. Please try again later.';
      case 504:
        return 'The request timed out. Please try again.';
      default:
        return status >= 500
          ? 'Something went wrong on our end. Please try again later.'
          : 'An error occurred. Please try again.';
    }
  }, []);

  /**
   * Determine if error is retryable based on status code
   */
  const isRetryable = useCallback((status?: number): boolean => {
    if (!status) return true;
    // Retry on server errors (5xx) and some client errors
    return status >= 500 || status === 408 || status === 429;
  }, []);

  /**
   * Handle API error with toast notification
   */
  const handleError = useCallback(
    (error: ApiError, options?: ErrorOptions) => {
      const status = error.response?.status;
      const title = options?.title || getErrorTitle(status);
      const description = options?.description || getErrorDescription(error);
      const showRetry = options?.showRetry ?? isRetryable(status);

      // Log error in development
      if (import.meta.env.DEV) {
        logger.error('API Error:', {
          status,
          message: description,
          error,
        });
      }

      // Show toast notification
      toast({
        variant: status && status >= 500 ? 'destructive' : 'default',
        title,
        description,
        action:
          showRetry && options?.onRetry ? (
            <ToastAction altText="Retry" onClick={options.onRetry}>
              Retry
            </ToastAction>
          ) : undefined,
        duration: status && status >= 500 ? 7000 : 5000, // Longer duration for server errors
      });
    },
    [toast, getErrorTitle, getErrorDescription, isRetryable]
  );

  /**
   * Handle network errors (no response from server)
   */
  const handleNetworkError = useCallback(
    (onRetry?: () => void) => {
      toast({
        variant: 'destructive',
        title: 'Network Error',
        description: 'Unable to connect to the server. Please check your internet connection.',
        action: onRetry ? (
          <ToastAction altText="Retry" onClick={onRetry}>
            Retry
          </ToastAction>
        ) : undefined,
        duration: 7000,
      });
    },
    [toast]
  );

  /**
   * Show success toast notification
   */
  const showSuccess = useCallback(
    (message: string, title: string = 'Success') => {
      toast({
        title,
        description: message,
        duration: 3000,
      });
    },
    [toast]
  );

  return {
    handleError,
    handleNetworkError,
    showSuccess,
    getErrorTitle,
    getErrorDescription,
    isRetryable,
  };
}

export default useApiError;
