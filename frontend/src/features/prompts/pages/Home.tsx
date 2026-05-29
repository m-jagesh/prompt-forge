import { logger } from '@core/utils/logger';
import { PromptListItem } from '@features/prompts/components/PromptListItem';
import { PromptListSkeleton } from '@features/prompts/components/PromptListSkeleton';
import { useContentCreationAllowed } from '@features/prompts/hooks/useContentCreationAllowed';
import { useInfinitePrompts } from '@features/prompts/hooks/useInfinitePrompts';
import { SearchBar } from '@features/search/components/SearchBar';
import { SortDropdown } from '@features/search/components/SortDropdown';
import { SortTabs } from '@features/search/components/SortTabs';
import { useSortState } from '@features/search/hooks/useSortState';
import { ErrorDisplay } from '@features/shared/components';
import { useIntersectionObserver } from '@features/shared/hooks/useIntersectionObserver';
import { AccountRestorationBanner } from '@features/users/components/AccountRestorationBanner';
import { Footer } from '@shared/components/Footer';
import { Header } from '@shared/components/Header';
import { useToast } from '@shared/hooks/use-toast';
import { ArrowUp, Loader2, PlusCircle } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';

const Home = () => {
  const navigate = useNavigate();
  const { sortMode, setSortMode } = useSortState();
  const { toast } = useToast();
  const canCreateContent = useContentCreationAllowed();

  // Retry state for error handling
  const [retryCount, setRetryCount] = useState(0);
  const MAX_RETRIES = 3;

  // Track scroll position for "Back to Top" button
  const [showBackToTop, setShowBackToTop] = useState(false);

  // Use infinite query for pagination
  const { data, fetchNextPage, hasNextPage, isFetchingNextPage, isLoading, error } =
    useInfinitePrompts(sortMode);

  // Flatten all pages into single array
  const allPrompts = data?.pages.flatMap((page) => page.items) ?? [];
  const itemCount = allPrompts.length;

  // Intersection observer for automatic infinite scroll
  const loadMoreRef = useIntersectionObserver(
    () => {
      if (hasNextPage && !isFetchingNextPage) {
        fetchNextPage();
        setRetryCount(0); // Reset retry counter when fetching
      }
    },
    { rootMargin: '100px', threshold: 0.1 }
  );

  // Scroll to top when sort mode changes
  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }, [sortMode]);

  // Track scroll position for Back to Top button
  useEffect(() => {
    const handleScroll = () => {
      const scrollY = window.scrollY;
      setShowBackToTop(itemCount > 100 && scrollY > 500);
    };

    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, [itemCount]);

  // Performance monitoring - warn if too many items loaded
  useEffect(() => {
    if (itemCount > 200) {
      logger.warn(
        `Performance: ${itemCount} prompts loaded. Consider resetting view or filtering.`
      );
    }
  }, [itemCount]);

  // Scroll to top handler
  const scrollToTop = () => {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  // Handle errors with toast notifications
  useEffect(() => {
    if (error) {
      toast({
        variant: 'destructive',
        title: 'Failed to load prompts',
        description: error instanceof Error ? error.message : 'Please try again later',
        duration: 4000,
      });
    }
  }, [error, toast]);

  return (
    <div className="min-h-screen bg-background">
      {/* Header */}
      <Header />

      {/* Account Restoration Banner (if account is deleted) */}
      <div className="container mx-auto max-w-5xl px-4 pt-4">
        <AccountRestorationBanner />
      </div>

      {/* Sticky Search and Sorting Controls */}
      <div className="sticky top-0 z-10 bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/80 border-b border-border/30">
        <section className="py-6 px-4">
          <div className="container mx-auto max-w-5xl">
            <h2 className="text-3xl md:text-4xl font-semibold text-center mb-6 text-foreground/70">
              Discover AI Prompts
            </h2>
            <div className="flex gap-2 mb-6">
              <div className="flex-1">
                <SearchBar />
              </div>
              {/* Submit button: Hidden for Admin/Moderator roles (enforced by useContentCreationAllowed hook) */}
              {canCreateContent && (
                <Button
                  onClick={async () => {
                    try {
                      await navigate('/submit');
                    } catch (err) {
                      const errorMsg = err instanceof Error ? err.message : 'Unknown error';
                      logger.error('Navigation to /submit failed', {
                        error: errorMsg,
                        userId: 'unknown',
                      });
                      toast({
                        variant: 'destructive',
                        title: 'Navigation failed',
                        description: 'Unable to navigate to submit page. Please try again.',
                      });
                    }
                  }}
                  size="default"
                  className="gap-2 px-4"
                >
                  <PlusCircle className="w-4 h-4" />
                  <span>Submit</span>
                </Button>
              )}
            </div>
            <div className="flex flex-col sm:flex-row gap-4 items-stretch sm:items-center">
              <div className="flex-1">
                <SortTabs value={sortMode} onChange={setSortMode} />
              </div>
              <div className="sm:w-auto">
                <SortDropdown value={sortMode} onChange={setSortMode} />
              </div>
            </div>
          </div>
        </section>
      </div>

      {/* Prompts List View */}
      <section className="py-8 px-4">
        <div className="container mx-auto max-w-5xl">
          {isLoading ? (
            <PromptListSkeleton />
          ) : error && !allPrompts ? (
            <ErrorDisplay error={error} />
          ) : allPrompts && allPrompts.length > 0 ? (
            <>
              <div className="divide-y divide-border/30">
                {allPrompts.map((prompt) => (
                  <PromptListItem key={prompt.id} prompt={prompt} />
                ))}
              </div>

              {/* Intersection observer trigger element */}
              <div ref={loadMoreRef} className="h-4" />

              {/* Loading more indicator */}
              {isFetchingNextPage && (
                <div className="flex justify-center items-center py-8 gap-2">
                  <Loader2 className="h-6 w-6 animate-spin text-primary" />
                  <span className="text-muted-foreground">Loading more...</span>
                </div>
              )}

              {/* Manual "Load More" button fallback */}
              {hasNextPage && !isFetchingNextPage && !error && (
                <div className="mt-6">
                  <Button onClick={() => fetchNextPage()} variant="outline" className="w-full">
                    Load More
                  </Button>
                </div>
              )}

              {/* Error UI with retry */}
              {error && (
                <div className="mt-6">
                  <ErrorDisplay error={error} />
                  {retryCount >= MAX_RETRIES ? (
                    <p className="text-sm text-muted-foreground text-center mt-4">
                      Unable to load more. Please refresh the page.
                    </p>
                  ) : (
                    <div className="flex justify-center mt-4">
                      <Button
                        onClick={() => {
                          setRetryCount((prev) => prev + 1);
                          fetchNextPage();
                        }}
                        variant="outline"
                        disabled={isFetchingNextPage}
                        className="gap-2"
                      >
                        {isFetchingNextPage ? (
                          <>
                            <Loader2 className="w-4 h-4 animate-spin" />
                            Retrying...
                          </>
                        ) : (
                          'Retry'
                        )}
                      </Button>
                    </div>
                  )}
                </div>
              )}

              {/* End of content message */}
              {!hasNextPage && !isLoading && (
                <div className="text-center py-8 text-muted-foreground">
                  You've reached the end! 🎉
                </div>
              )}
            </>
          ) : (
            <div className="border border-border/30 rounded-lg py-12 text-center text-muted-foreground">
              <p>No prompts found for this sort. Try a different view!</p>
            </div>
          )}
        </div>
      </section>

      {/* Footer */}
      <Footer />

      {/* Back to Top Button */}
      {showBackToTop && (
        <Button
          onClick={scrollToTop}
          className="fixed bottom-8 right-8 z-50 rounded-full w-12 h-12 p-0 shadow-lg hover:shadow-xl transition-all"
          size="icon"
          aria-label="Back to top"
        >
          <ArrowUp className="h-5 w-5" />
        </Button>
      )}
    </div>
  );
};

export default Home;
