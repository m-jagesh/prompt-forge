import { useAuth } from '@core/contexts/AuthContext';
import { useBookmarks, useRemoveBookmark } from '@features/bookmarks/hooks/useBookmarks';
import { PromptListItem } from '@features/prompts/components/PromptListItem';
import { PromptListSkeleton } from '@features/prompts/components/PromptListSkeleton';
import { ErrorDisplay } from '@features/shared/components';
import { Footer } from '@shared/components/Footer';
import { Header } from '@shared/components/Header';
import { useToast } from '@shared/hooks/use-toast';
import { Bookmark, X } from '@shared/icons';
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from '@shared/ui/alert-dialog';
import { Button } from '@shared/ui/button';
import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';

export default function BookmarksPage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const { data: bookmarks, isLoading, error, refetch } = useBookmarks();
  const removeBookmarkMutation = useRemoveBookmark();
  const navigate = useNavigate();
  const { toast } = useToast();
  const [showRemoveDialog, setShowRemoveDialog] = useState(false);
  const [selectedBookmark, setSelectedBookmark] = useState<{
    id: string;
    title?: string;
  } | null>(null);

  const handleRemoveClick = (bookmarkId: string, promptTitle?: string) => {
    setSelectedBookmark({ id: bookmarkId, title: promptTitle });
    setShowRemoveDialog(true);
  };

  const confirmRemove = async () => {
    if (!selectedBookmark) return;

    try {
      await removeBookmarkMutation.mutateAsync(selectedBookmark.id);
      toast({
        title: 'Bookmark removed',
        description: selectedBookmark.title
          ? `Removed "${selectedBookmark.title}" from bookmarks`
          : 'Bookmark removed successfully',
      });
    } catch (error) {
      toast({
        variant: 'destructive',
        title: 'Error',
        description: error instanceof Error ? error.message : 'Failed to remove bookmark',
      });
    } finally {
      setShowRemoveDialog(false);
      setSelectedBookmark(null);
    }
  };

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
            <Bookmark className="h-8 w-8 text-primary" />
            <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-primary via-purple-500 to-pink-500 bg-clip-text text-transparent">
              My Bookmarks
            </h1>
          </div>
          <p className="text-muted-foreground">
            {bookmarks && bookmarks.length > 0
              ? `${bookmarks.length} saved ${bookmarks.length === 1 ? 'prompt' : 'prompts'}`
              : "You haven't bookmarked any prompts yet"}
          </p>
        </div>
      </section>

      {/* Bookmarks List View */}
      <section className="py-8 px-4 flex-1">
        <div className="container mx-auto max-w-5xl">
          {isLoading ? (
            <PromptListSkeleton />
          ) : error ? (
            <ErrorDisplay error={error} />
          ) : bookmarks && bookmarks.length > 0 ? (
            <div className="divide-y divide-border/30">
              {bookmarks.map((bookmark) => (
                <div key={bookmark.id} className="relative group">
                  {/* Remove button overlay */}
                  <div className="absolute top-6 right-6 z-10 opacity-0 group-hover:opacity-100 transition-opacity">
                    <Button
                      variant="ghost"
                      size="icon"
                      onClick={(e) => {
                        e.preventDefault();
                        handleRemoveClick(bookmark.id, bookmark.promptTitle);
                      }}
                      disabled={removeBookmarkMutation.isPending}
                      className="text-destructive hover:text-destructive hover:bg-destructive/10 rounded-full"
                      aria-label="Remove bookmark"
                    >
                      <X className="h-4 w-4" />
                    </Button>
                  </div>

                  {/* Prompt item - converting bookmark data to prompt format */}
                  <PromptListItem
                    hideStats={true}
                    prompt={{
                      id: bookmark.promptId,
                      title: bookmark.promptTitle || 'Untitled Prompt',
                      description: bookmark.promptDescription || '',
                      promptType: '',
                      targetModels: [],
                      languages: [],
                      useCaseTags: [],
                      upvotes: 0,
                      downvotes: 0,
                      commentCount: 0,
                      viewCount: 0,
                      copyCount: 0,
                      createdAt: bookmark.createdAt,
                      averageRating: undefined,
                      ratingCount: 0,
                    }}
                  />
                </div>
              ))}
            </div>
          ) : (
            <div className="border border-border/30 rounded-lg py-20 text-center">
              <Bookmark className="h-16 w-16 mx-auto text-muted-foreground/40 mb-4" />
              <h3 className="text-xl font-semibold text-foreground mb-2">No bookmarks yet</h3>
              <p className="text-muted-foreground mb-6">
                Start bookmarking prompts to save them for later
              </p>
              <Button onClick={() => navigate('/')} size="lg">
                Browse Prompts
              </Button>
            </div>
          )}
        </div>
      </section>

      {/* Footer */}
      <Footer />

      {/* Remove Confirmation Dialog */}
      <AlertDialog open={showRemoveDialog} onOpenChange={setShowRemoveDialog}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Remove bookmark?</AlertDialogTitle>
            <AlertDialogDescription>
              {selectedBookmark?.title
                ? `Are you sure you want to remove "${selectedBookmark.title}" from your bookmarks?`
                : 'Are you sure you want to remove this bookmark?'}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancel</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmRemove}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Remove
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
