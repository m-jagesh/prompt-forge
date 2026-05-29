import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { renderHook } from '@testing-library/react';
import { useIntersectionObserver } from '@features/shared/hooks/useIntersectionObserver';

// Mock IntersectionObserver
const mockIntersectionObserver = vi.fn();
const mockObserve = vi.fn();
const mockUnobserve = vi.fn();
const mockDisconnect = vi.fn();

describe('useIntersectionObserver', () => {
  beforeEach(() => {
    vi.clearAllMocks();

    mockIntersectionObserver.mockImplementation((callback) => {
      return {
        observe: mockObserve,
        unobserve: mockUnobserve,
        disconnect: mockDisconnect,
        root: null,
        rootMargin: '',
        thresholds: [],
        takeRecords: () => [],
      };
    });

    global.IntersectionObserver = mockIntersectionObserver as any;
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('TEST-006: calls callback when element intersects', () => {
    const mockCallback = vi.fn();
    const mockElement = document.createElement('div');

    const { result } = renderHook(() =>
      useIntersectionObserver(mockCallback, {
        rootMargin: '100px',
        threshold: 0.1,
      })
    );

    // Simulate setting the ref
    result.current(mockElement);

    // Verify IntersectionObserver was created with correct options
    expect(mockIntersectionObserver).toHaveBeenCalledWith(
      expect.any(Function),
      expect.objectContaining({
        rootMargin: '100px',
        threshold: 0.1,
      })
    );

    // Verify observe was called with the element
    expect(mockObserve).toHaveBeenCalledWith(mockElement);

    // Simulate intersection
    const observerCallback = mockIntersectionObserver.mock.calls[0][0];
    observerCallback(
      [
        {
          isIntersecting: true,
          target: mockElement,
          intersectionRatio: 0.5,
          boundingClientRect: {} as DOMRectReadOnly,
          intersectionRect: {} as DOMRectReadOnly,
          rootBounds: null,
          time: Date.now(),
        },
      ],
      {
        observe: mockObserve,
        unobserve: mockUnobserve,
        disconnect: mockDisconnect,
      } as any
    );

    // Verify callback was called
    expect(mockCallback).toHaveBeenCalledTimes(1);
  });

  it('TEST-007: disconnects observer on unmount', () => {
    const mockCallback = vi.fn();
    const mockElement = document.createElement('div');

    const { result, unmount } = renderHook(() =>
      useIntersectionObserver(mockCallback)
    );

    result.current(mockElement);

    // Verify observe was called
    expect(mockObserve).toHaveBeenCalledWith(mockElement);

    // Unmount the hook
    unmount();

    // Verify disconnect was called
    expect(mockDisconnect).toHaveBeenCalledTimes(1);
  });

  it('TEST-008: does not call callback when not intersecting', () => {
    const mockCallback = vi.fn();
    const mockElement = document.createElement('div');

    const { result } = renderHook(() => useIntersectionObserver(mockCallback));

    result.current(mockElement);

    // Simulate non-intersection
    const observerCallback = mockIntersectionObserver.mock.calls[0][0];
    observerCallback(
      [
        {
          isIntersecting: false,
          target: mockElement,
          intersectionRatio: 0,
          boundingClientRect: {} as DOMRectReadOnly,
          intersectionRect: {} as DOMRectReadOnly,
          rootBounds: null,
          time: Date.now(),
        },
      ],
      {
        observe: mockObserve,
        unobserve: mockUnobserve,
        disconnect: mockDisconnect,
      } as any
    );

    // Callback should not be called when not intersecting
    expect(mockCallback).not.toHaveBeenCalled();
  });

  it('TEST-009: handles null ref gracefully', () => {
    const mockCallback = vi.fn();

    const { result } = renderHook(() => useIntersectionObserver(mockCallback));

    // Call with null (simulating unset ref)
    result.current(null);

    // Should not crash, observe should not be called
    expect(mockObserve).not.toHaveBeenCalled();
  });

  it('TEST-010: uses default options when none provided', () => {
    const mockCallback = vi.fn();
    const mockElement = document.createElement('div');

    const { result } = renderHook(() => useIntersectionObserver(mockCallback));

    result.current(mockElement);

    // Verify IntersectionObserver was created with default options
    expect(mockIntersectionObserver).toHaveBeenCalledWith(
      expect.any(Function),
      expect.objectContaining({
        root: null,
        rootMargin: '0px',
        threshold: 0,
      })
    );
  });

  it('TEST-011: cleans up previous observer when ref changes', () => {
    const mockCallback = vi.fn();
    const mockElement1 = document.createElement('div');
    const mockElement2 = document.createElement('div');

    const { result } = renderHook(() => useIntersectionObserver(mockCallback));

    // Set first element
    result.current(mockElement1);
    expect(mockObserve).toHaveBeenCalledWith(mockElement1);

    // Change to second element
    result.current(mockElement2);

    // Should disconnect previous observer and create new one
    expect(mockDisconnect).toHaveBeenCalled();
    expect(mockObserve).toHaveBeenCalledWith(mockElement2);
  });
});
