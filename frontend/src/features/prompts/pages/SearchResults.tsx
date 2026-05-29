import { logger } from '@core/utils/logger';
import { PromptListItem } from '@features/prompts/components/PromptListItem';
import { PromptListSkeleton } from '@features/prompts/components/PromptListSkeleton';
import { FilterBadge } from '@features/search/components/FilterBadge';
import { FilterButton } from '@features/search/components/FilterButton';
import { FilterPanel } from '@features/search/components/FilterPanel';
import { MobileFilterSheet } from '@features/search/components/MobileFilterSheet';
import { SearchBar } from '@features/search/components/SearchBar';
import { SortDropdown } from '@features/search/components/SortDropdown';
import { useFilterOptions } from '@features/search/hooks/useFilterOptions';
import { useInfiniteSearchPrompts } from '@features/search/hooks/useInfiniteSearchPrompts';
import { useSearchFilters } from '@features/search/hooks/useSearchFilters';
import { ErrorDisplay } from '@features/shared/components';
import { useIntersectionObserver } from '@features/shared/hooks/useIntersectionObserver';
import { SortMode } from '@features/shared/types';
import { Footer } from '@shared/components/Footer';
import { Header } from '@shared/components/Header';
import { useToast } from '@shared/hooks/use-toast';
import { ArrowLeft, ArrowUp, Loader2 } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';

const SearchResults = () => {
  const {
    filters,
    updateFilters,
    searchTerm,
    sortBy,
    setSortBy,
    hasActiveFilters,
    activeFilterCount,
  } = useSearchFilters();
  const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);
  const { toast } = useToast();

  // Retry state for error handling
  const [retryCount, setRetryCount] = useState(0);
  const MAX_RETRIES = 3;

  // Track scroll position for "Back to Top" button
  const [showBackToTop, setShowBackToTop] = useState(false);

  // Check if filter options API failed (for warning banner)
  const { isError: filterOptionsError } = useFilterOptions();

  // Use infinite query for pagination with search and filters
  const { data, fetchNextPage, hasNextPage, isFetchingNextPage, isLoading, error } =
    useInfiniteSearchPrompts({ searchTerm, filters, sortBy });

  // Flatten all pages into single array
  const allPrompts = data?.pages.flatMap((page) => page.items) ?? [];
  const resultCount = allPrompts.length;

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

  // Scroll to top when filters, search term, or sort changes
  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }, [searchTerm, filters, sortBy]);

  // Track scroll position for Back to Top button
  useEffect(() => {
    const handleScroll = () => {
      const scrollY = window.scrollY;
      setShowBackToTop(resultCount > 100 && scrollY > 500);
    };

    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, [resultCount]);

  // Performance monitoring - warn if too many items loaded
  useEffect(() => {
    if (resultCount > 200) {
      logger.warn(
        `Performance: ${resultCount} search results loaded. Consider adding more filters.`
      );
    }
  }, [resultCount]);

  // Scroll to top handler
  const scrollToTop = () => {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  // Handle errors with toast notifications
  useEffect(() => {
    if (error) {
      toast({
        variant: 'destructive',
        title: 'Failed to load search results',
        description: error instanceof Error ? error.message : 'Please try again later',
        duration: 4000,
      });
    }
  }, [error, toast]);

  // Helper to remove individual filter
  const removeFilter = (category: 'targetModels' | 'languages' | 'useCaseTags', value: string) => {
    updateFilters({
      ...filters,
      [category]: filters[category].filter((v) => v !== value),
    });
  };

  // Helper to remove prompt type filter
  const removePromptTypeFilter = () => {
    updateFilters({
      ...filters,
      promptType: undefined,
    });
  };

  return (
    <div className="min-h-screen bg-background">
      {/* Header */}
      <Header showSubmitButton={false} />

      {/* Sticky Search Section */}
      <div className="sticky top-0 z-10 bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/80 border-b border-border/30">
        <section className="py-4 px-4">
          <div className="container mx-auto">
            <SearchBar />
          </div>
        </section>
      </div>

      {/* Results with Sidebar */}
      <section className="py-8 px-4">
        <div className="container mx-auto max-w-7xl">
          {/* Mobile Filter Button */}
          <div className="md:hidden mb-6">
            <FilterButton
              activeFilterCount={activeFilterCount}
              onClick={() => setMobileFiltersOpen(true)}
            />
          </div>

          <div className="flex gap-8">
            {/* Filter Sidebar - Desktop only */}
            <aside className="hidden md:block w-64 flex-shrink-0">
              <div className="sticky top-8">
                <FilterPanel
                  activeFilters={filters}
                  onFiltersChange={updateFilters}
                  showWarning={filterOptionsError}
                />
              </div>
            </aside>

            {/* Main Content */}
            <div className="flex-1 min-w-0">
              <div className="flex items-center gap-4 mb-6">
                <Link to="/">
                  <Button variant="ghost" size="sm" className="gap-2">
                    <ArrowLeft className="w-4 h-4" />
                    Back
                  </Button>
                </Link>
                <h2 className="text-2xl font-semibold text-foreground">
                  {searchTerm ? `Search results for "${searchTerm}"` : ' '}
                </h2>
              </div>

              {/* Sort and Results Count */}
              <div className="flex items-center justify-between mb-4">
                <p className="text-muted-foreground">
                  Found {resultCount}+ {resultCount === 1 ? 'result' : 'results'}
                </p>
                <SortDropdown value={sortBy as SortMode} onChange={(mode) => setSortBy(mode)} />
              </div>

              {/* Active Filter Badges */}
              {hasActiveFilters && (
                <div className="flex flex-wrap gap-2 mb-6">
                  {filters.promptType && (
                    <FilterBadge
                      key={`type-${filters.promptType}`}
                      category="Type"
                      value={filters.promptType}
                      onRemove={removePromptTypeFilter}
                    />
                  )}
                </div>
              )}

              <div className="space-y-4">
                {isLoading ? (
                  <PromptListSkeleton />
                ) : error && !allPrompts.length ? (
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
                        <Button
                          onClick={() => fetchNextPage()}
                          variant="outline"
                          className="w-full"
                        >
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
                              {isFetchingNextPage && <Loader2 className="h-4 w-4 animate-spin" />}
                              Retry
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
                ) : searchTerm || hasActiveFilters ? (
                  <div className="text-center py-12 text-muted-foreground">
                    <p>
                      No prompts match your filters{searchTerm && ` or search for "${searchTerm}"`}
                    </p>
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() =>
                        updateFilters({ targetModels: [], languages: [], useCaseTags: [] })
                      }
                      className="mt-4"
                    >
                      Clear Filters
                    </Button>
                  </div>
                ) : null}
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Mobile Filter Sheet */}
      <MobileFilterSheet
        open={mobileFiltersOpen}
        onOpenChange={setMobileFiltersOpen}
        activeFilters={filters}
        onFiltersChange={updateFilters}
        showWarning={filterOptionsError}
      />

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

export default SearchResults;
