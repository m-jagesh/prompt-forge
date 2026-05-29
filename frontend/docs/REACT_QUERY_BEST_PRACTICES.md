# React Query Best Practices

**PERF-018: React Query Optimization**  
**Last Updated**: November 14, 2025

---

## Overview

This document outlines best practices for using TanStack Query (React Query) v5 in PromptVault. Following these patterns ensures optimal performance, consistent caching, and excellent user experience.

---

## Table of Contents

1. [Query Keys](#query-keys)
2. [Cache Configuration](#cache-configuration)
3. [Optimistic Updates](#optimistic-updates)
4. [Mutations](#mutations)
5. [Prefetching](#prefetching)
6. [Error Handling](#error-handling)
7. [Common Patterns](#common-patterns)
8. [Performance Tips](#performance-tips)

---

## Query Keys

### Always Use Centralized Keys

❌ **Bad**: Hardcoded query keys
```tsx
const { data } = useQuery({
  queryKey: ['prompts', id],  // Inconsistent, hard to invalidate
});
```

✅ **Good**: Centralized query keys
```tsx
import { queryKeys } from '@shared/lib/queryKeys';

const { data } = useQuery({
  queryKey: queryKeys.prompts.detail(id),  // Consistent, easy to invalidate
});
```

### Query Key Structure

Query keys follow a hierarchical structure for easy invalidation:

```typescript
queryKeys.prompts.all              // ['prompts']
queryKeys.prompts.lists()          // ['prompts', 'list']
queryKeys.prompts.list(filters)    // ['prompts', 'list', { ...filters }]
queryKeys.prompts.details()        // ['prompts', 'detail']
queryKeys.prompts.detail(id)       // ['prompts', 'detail', id]
```

This allows granular invalidation:

```typescript
// Invalidate ALL prompt queries
queryClient.invalidateQueries({ queryKey: queryKeys.prompts.all });

// Invalidate only prompt lists
queryClient.invalidateQueries({ queryKey: queryKeys.prompts.lists() });

// Invalidate specific prompt
queryClient.invalidateQueries({ queryKey: queryKeys.prompts.detail(id) });
```

---

## Cache Configuration

### Cache Times Per Data Type

Different data has different change frequencies. Use appropriate cache times:

| Data Type | staleTime | gcTime | Reason |
|-----------|-----------|--------|--------|
| **Prompt Lists** | 3 min | 10 min | Moderate change frequency |
| **Prompt Details** | 10 min | 30 min | Changes less often |
| **Comments** | 2 min | 5 min | More dynamic, users expect fresh data |
| **User Actions** | 30 sec | 2 min | Should reflect immediately |
| **Version History** | 30 min | 1 hour | Rarely changes |

### Usage Example

```tsx
import { cacheConfig } from '@shared/lib/queryKeys';

const { data } = useQuery({
  queryKey: queryKeys.prompts.detail(id),
  queryFn: () => apiClient.get(`/prompts/${id}`),
  ...cacheConfig.promptDetail,  // Apply staleTime and gcTime
});
```

### Global Defaults

Global defaults are set in `App.tsx`:

```typescript
const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 5 * 60 * 1000,        // 5 minutes
      gcTime: 10 * 60 * 1000,          // 10 minutes
      retry: 2,
      retryDelay: (attempt) => Math.min(1000 * 2 ** attempt, 4000),
      refetchOnWindowFocus: false,      // Don't refetch on window focus
      refetchOnMount: false,            // Don't refetch on mount if fresh
      refetchOnReconnect: true,         // Refetch on reconnect
    },
  },
});
```

---

## Optimistic Updates

Optimistic updates provide instant feedback by updating the UI before the server responds.

### Using Optimistic Update Utilities

```tsx
import { optimisticallyUpdateVote } from '@shared/lib/optimisticUpdates';
import { queryKeys } from '@shared/lib/queryKeys';

const votePrompt = useMutation({
  mutationFn: (vars: { promptId: string; voteType: 'upvote' | 'downvote' }) => 
    voteApi.vote(vars.promptId, vars.voteType),
  
  // Update cache immediately
  onMutate: ({ promptId, voteType }) => {
    optimisticallyUpdateVote(queryClient, promptId, voteType, null);
  },
  
  // Refetch on error to ensure consistency
  onError: (error, { promptId }) => {
    queryClient.invalidateQueries({ queryKey: queryKeys.prompts.detail(promptId) });
  },
});
```

### Available Optimistic Update Utilities

- `optimisticallyUpdateVote(queryClient, promptId, voteType, previousVote)`
- `optimisticallyAddComment(queryClient, promptId, comment)`
- `optimisticallyRemoveComment(queryClient, promptId, commentId)`
- `optimisticallyUpdateRating(queryClient, promptId, rating, previousRating)`
- `optimisticallyUpdateBookmark(queryClient, promptId, isBookmarked)`
- `optimisticallyIncrementCopyCount(queryClient, promptId)`

---

## Mutations

### Using useOptimisticMutation

For mutations with optimistic updates:

```tsx
import { useOptimisticMutation } from '@shared/hooks/useOptimisticMutation';
import { optimisticallyAddComment } from '@shared/lib/optimisticUpdates';

const createComment = useOptimisticMutation({
  mutationFn: async (vars: { promptId: string; text: string }) => {
    return await commentApi.create(vars.promptId, vars.text);
  },
  
  // Optimistic update
  optimisticUpdate: (queryClient, vars) => {
    const tempComment = {
      id: `temp-${Date.now()}`,
      text: vars.text,
      author: { username: currentUser.username },
      createdAt: new Date().toISOString(),
    };
    optimisticallyAddComment(queryClient, vars.promptId, tempComment);
    return { tempComment, promptId: vars.promptId };
  },
  
  // Rollback on error
  rollback: (queryClient, context) => {
    queryClient.invalidateQueries({ 
      queryKey: queryKeys.comments.list(context.promptId) 
    });
  },
  
  successMessage: 'Comment posted!',
  errorMessage: 'Failed to post comment',
});
```

### Using useSimpleMutation

For simple mutations without optimistic updates:

```tsx
import { useSimpleMutation } from '@shared/hooks/useOptimisticMutation';

const deletePrompt = useSimpleMutation({
  mutationFn: async (id: string) => {
    return await promptApi.delete(id);
  },
  
  successMessage: 'Prompt deleted successfully',
  errorMessage: 'Failed to delete prompt',
  
  onSuccess: () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.prompts.all });
    navigate('/');
  },
});
```

---

## Prefetching

Prefetching loads data in the background before the user needs it.

### Hover-Based Prefetching

```tsx
import { prefetchPromptDetail } from '@shared/lib/prefetching';

<PromptCard
  prompt={prompt}
  onMouseEnter={() => prefetchPromptDetail(queryClient, prompt.id)}
/>
```

### Route-Based Prefetching

```tsx
import { prefetchComments } from '@shared/lib/prefetching';

function PromptDetailPage({ promptId }: { promptId: string }) {
  // Prefetch comments when page loads
  useEffect(() => {
    prefetchComments(queryClient, promptId);
  }, [promptId]);
  
  return <div>...</div>;
}
```

### Search-As-You-Type Prefetching

```tsx
import { prefetchSearchResults } from '@shared/lib/prefetching';
import { debounce } from 'lodash';

const debouncedPrefetch = useMemo(
  () => debounce((query: string) => {
    if (query.length >= 3) {
      prefetchSearchResults(queryClient, query);
    }
  }, 300),
  []
);

<input onChange={(e) => debouncedPrefetch(e.target.value)} />
```

### Available Prefetch Utilities

- `prefetchPromptDetail(queryClient, promptId)`
- `prefetchComments(queryClient, promptId)`
- `prefetchVersionHistory(queryClient, promptId)`
- `prefetchUserProfile(queryClient, username)`
- `prefetchNextPromptPage(queryClient, sortMode, currentPage)`
- `prefetchSearchResults(queryClient, query, filters)`
- `prefetchLeaderboard(queryClient, type)`
- `prefetchMultiplePrompts(queryClient, promptIds)`

---

## Error Handling

### Automatic Error Handling

Mutations using `useOptimisticMutation` or `useSimpleMutation` automatically show error toasts.

### Custom Error Handling

```tsx
const { data, error, isError } = useQuery({
  queryKey: queryKeys.prompts.detail(id),
  queryFn: () => apiClient.get(`/prompts/${id}`),
  retry: (failureCount, error) => {
    // Don't retry on 404
    if (error?.response?.status === 404) return false;
    return failureCount < 2;
  },
});

if (isError) {
  return <ErrorMessage error={error} />;
}
```

### Retry Configuration

```typescript
// Exponential backoff (1s, 2s, 4s max)
retryDelay: (attemptIndex) => Math.min(1000 * 2 ** attemptIndex, 4000)

// Custom retry logic
retry: (failureCount, error) => {
  if (error?.response?.status === 404) return false;  // Don't retry 404
  if (error?.response?.status >= 500) return failureCount < 3;  // Retry server errors
  return false;  // Don't retry other errors
}
```

---

## Common Patterns

### Infinite Scrolling

Already implemented in `useInfinitePrompts`:

```tsx
const { 
  data, 
  fetchNextPage, 
  hasNextPage, 
  isFetchingNextPage 
} = useInfinitePrompts('recent');

const allPrompts = data?.pages.flatMap(page => page.items) ?? [];
```

### Dependent Queries

Wait for one query before running another:

```tsx
const { data: prompt } = useQuery({
  queryKey: queryKeys.prompts.detail(promptId),
  queryFn: () => apiClient.get(`/prompts/${promptId}`),
});

const { data: author } = useQuery({
  queryKey: ['users', prompt?.authorId],
  queryFn: () => apiClient.get(`/users/${prompt.authorId}`),
  enabled: !!prompt?.authorId,  // Only run when promptId exists
});
```

### Polling/Auto-Refetch

```tsx
const { data } = useQuery({
  queryKey: ['notifications'],
  queryFn: () => apiClient.get('/notifications'),
  refetchInterval: 30000,  // Refetch every 30 seconds
  refetchIntervalInBackground: false,  // Stop when tab not active
});
```

---

## Performance Tips

### 1. **Use Selective Query Invalidation**

❌ **Bad**: Invalidate too broadly
```tsx
queryClient.invalidateQueries();  // Invalidates EVERYTHING
```

✅ **Good**: Invalidate selectively
```tsx
queryClient.invalidateQueries({ queryKey: queryKeys.prompts.detail(id) });
```

### 2. **Avoid Unnecessary Refetches**

```tsx
const { data } = useQuery({
  queryKey: queryKeys.prompts.detail(id),
  queryFn: () => apiClient.get(`/prompts/${id}`),
  refetchOnMount: false,        // Don't refetch on mount if data is fresh
  refetchOnWindowFocus: false,  // Don't refetch on window focus
});
```

### 3. **Use Optimistic Updates**

Optimistic updates make your app feel instant.

### 4. **Prefetch on Hover**

Prefetch data when user hovers over links - instant navigation!

### 5. **Set Appropriate Stale Times**

Longer stale times = fewer requests = better performance

### 6. **Use Request Deduplication**

React Query automatically deduplicates concurrent requests with the same query key.

### 7. **Monitor Cache Size**

Too many cached queries can use excessive memory. Use `gcTime` to control cache lifetime.

---

## Debugging

### React Query DevTools

Already integrated in dev mode:

```tsx
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';

<QueryClientProvider client={queryClient}>
  <App />
  <ReactQueryDevtools initialIsOpen={false} />
</QueryClientProvider>
```

### Inspect Cache

```typescript
// Get all queries
const queries = queryClient.getQueryCache().getAll();

// Get specific query state
const queryState = queryClient.getQueryState(queryKeys.prompts.detail(id));
console.log(queryState);  // { data, status, fetchStatus, etc. }

// Get query data
const data = queryClient.getQueryData(queryKeys.prompts.detail(id));
```

---

## Summary

✅ **DO**:
- Use centralized query keys
- Set appropriate stale times per data type
- Use optimistic updates for instant feedback
- Prefetch on hover and route changes
- Handle errors consistently
- Monitor cache size

❌ **DON'T**:
- Hardcode query keys
- Invalidate too broadly
- Ignore optimistic updates
- Forget to handle errors
- Set staleTime too short (causes excessive requests)
- Forget to test with network throttling

---

**Related Files**:
- `features/shared/lib/queryKeys.ts` - Centralized query keys and cache config
- `features/shared/lib/optimisticUpdates.ts` - Optimistic update utilities
- `features/shared/lib/prefetching.ts` - Prefetch utilities
- `features/shared/hooks/useOptimisticMutation.ts` - Mutation hooks
- `App.tsx` - Query client configuration

---

**Last Updated**: November 14, 2025  
**PERF-018**: React Query Optimization
