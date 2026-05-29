import { promptsApi } from '@core/api';
import { useAuth } from '@core/contexts/AuthContext';
import { PromptListItem } from '@features/prompts/components/PromptListItem';
import { PromptListSkeleton } from '@features/prompts/components/PromptListSkeleton';
import { SortTabs } from '@features/search/components/SortTabs';
import { useSortState } from '@features/search/hooks/useSortState';
import { ErrorDisplay } from '@features/shared/components';
import { Footer } from '@shared/components/Footer';
import { Header } from '@shared/components/Header';
import { FileText } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';

export default function MyPromptsPage() {
  const { user, isAuthenticated, isLoading: authLoading } = useAuth();
  const navigate = useNavigate();
  const { sortMode, setSortMode } = useSortState();

  const {
    data: prompts,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['my-prompts', user?.id, sortMode],
    queryFn: async () => {
      if (!user?.id) return [];
      // Fetch prompts created by the current user using ownerUserId filter
      const response = await promptsApi.list({
        ownerUserId: user.id,
        page: 1,
        pageSize: 100,
        sort: sortMode, // Add sort parameter
      });
      return response.items;
    },
    enabled: !!user?.id,
    staleTime: 0, // Always consider data stale - refetch on mount
    refetchOnMount: true, // Refetch when component mounts
    refetchOnWindowFocus: true, // Refetch when user returns to tab
  });

  // Threshold logic: Hide controls and reset to "newest" when <6 prompts
  useEffect(() => {
    if (prompts && prompts.length < 6 && sortMode !== 'newest') {
      setSortMode('newest');
    }
  }, [prompts?.length, sortMode, setSortMode]);

  // Determine if sort controls should be visible (6+ prompts)
  const showSortControls = prompts && prompts.length >= 6;

  // Auth loading state
  if (authLoading) {
    return (
      <div className="min-h-screen bg-background flex flex-col">
        <Header showSubmitButton={true} />
        <div className="flex-1 flex items-center justify-center">
          <div className="text-muted-foreground">Loading...</div>
        </div>
      </div>
    );
  }

  // Redirect to login if not authenticated
  if (!isAuthenticated) {
    return <Navigate to="/auth/login" replace />;
  }

  return (
    <div className="min-h-screen bg-background flex flex-col">
      {/* Header */}
      <Header showSubmitButton={true} />

      {/* Page Title Section */}
      <section className="py-8 px-4 bg-gradient-to-b from-primary/5 to-transparent border-b border-border/30">
        <div className="container mx-auto max-w-5xl">
          <div className="flex items-center gap-3 mb-2">
            <FileText className="h-8 w-8 text-primary" />
            <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-primary via-purple-500 to-pink-500 bg-clip-text text-transparent">
              My Prompts
            </h1>
          </div>
          <p className="text-muted-foreground">
            {prompts && prompts.length > 0
              ? `${prompts.length} ${prompts.length === 1 ? 'prompt' : 'prompts'} created`
              : "You haven't created any prompts yet"}
          </p>
        </div>
      </section>

      {/* Sort Controls - Only shown when user has 6+ prompts */}
      {showSortControls && (
        <div className="py-4 px-4 border-b border-border/30">
          <div className="container mx-auto max-w-5xl">
            <SortTabs value={sortMode} onChange={setSortMode} />
          </div>
        </div>
      )}

      {/* Prompts List View */}
      <section className="py-8 px-4 flex-1">
        <div className="container mx-auto max-w-5xl">
          {isLoading ? (
            <PromptListSkeleton />
          ) : error ? (
            <ErrorDisplay error={error} />
          ) : prompts && prompts.length > 0 ? (
            <div className="divide-y divide-border/30">
              {prompts.map((prompt) => (
                <PromptListItem key={prompt.id} prompt={prompt} />
              ))}
            </div>
          ) : (
            <div className="border border-border/30 rounded-lg py-20 text-center">
              <FileText className="h-16 w-16 mx-auto text-muted-foreground/40 mb-4" />
              <h3 className="text-xl font-semibold text-foreground mb-2">No prompts yet</h3>
              <p className="text-muted-foreground mb-6">
                Start creating prompts to share with the community
              </p>
              <Button onClick={() => navigate('/submit')} size="lg">
                Create Your First Prompt
              </Button>
            </div>
          )}
        </div>
      </section>

      {/* Footer */}
      <Footer />
    </div>
  );
}
