/**
 * Hook to warn users about unsaved changes when navigating away or closing the page
 * Feature 1.4: Prompt Edit/Delete - User Story 2
 */
import { useEffect } from 'react';
import { useBlocker } from 'react-router-dom';

interface UseUnsavedChangesWarningOptions {
  /**
   * Whether there are unsaved changes to warn about
   */
  hasUnsavedChanges: boolean;

  /**
   * Custom message for the warning dialog (optional)
   */
  message?: string;
}

/**
 * Warns users about unsaved changes in two scenarios:
 * 1. Browser navigation (using React Router's useBlocker)
 * 2. Browser close/refresh (using beforeunload event)
 *
 * @param options Configuration for unsaved changes warning
 */
export function useUnsavedChangesWarning({
  hasUnsavedChanges,
  message = 'You have unsaved changes. Are you sure you want to leave?',
}: UseUnsavedChangesWarningOptions) {
  // Block navigation within the app using React Router v6 useBlocker
  const blocker = useBlocker(
    ({ currentLocation, nextLocation }) =>
      hasUnsavedChanges && currentLocation.pathname !== nextLocation.pathname
  );

  // Handle browser close/refresh with beforeunload event
  useEffect(() => {
    if (!hasUnsavedChanges) return;

    const handleBeforeUnload = (e: BeforeUnloadEvent) => {
      // Modern browsers show a generic message, but we still need to set returnValue
      e.preventDefault();
      e.returnValue = message;
      return message;
    };

    window.addEventListener('beforeunload', handleBeforeUnload);

    return () => {
      window.removeEventListener('beforeunload', handleBeforeUnload);
    };
  }, [hasUnsavedChanges, message]);

  return {
    blocker,
    hasUnsavedChanges,
  };
}
