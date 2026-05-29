import { promptsApi } from '@core/api';
import { FormatToggle, type ContentFormat } from '@features/prompts/components/FormatToggle';
import { usePromptPreview } from '@features/prompts/hooks/usePromptPreview';
import { useUnsavedChangesWarning } from '@features/prompts/hooks/useUnsavedChangesWarning';
import { MetadataSelect, PageLayout } from '@shared/components';
import { toast } from '@shared/hooks/use-toast';
import { usePromptTypesConfig } from '@shared/hooks/useMetadataConfig';
import { AlertCircle, ArrowLeft, Plus, Save, X } from '@shared/icons';
import { isMetadataArchived } from '@shared/lib/metadataDisplay';
import { Alert, AlertDescription } from '@shared/ui/alert';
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
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { Textarea } from '@shared/ui/textarea';
import { useMutation, useQuery } from '@tanstack/react-query';
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';

const PREDEFINED_TAGS = [
  'Unit Testing',
  'Architecture',
  'Code Review',
  'Refactoring',
  'API Design',
  'Database',
  'Performance',
  'Security',
  'Documentation',
  'Debugging',
  'Design Patterns',
  'Clean Code',
  'SOLID Principles',
  'Microservices',
  'REST API',
  'GraphQL',
  'Dependency Injection',
  'Entity Framework',
  'LINQ',
  'Async/Await',
  'Error Handling',
  'Logging',
  'Testing',
  'CI/CD',
  'Docker',
  'Azure',
  'AWS',
  'Git',
  'Code Generation',
  'Migration',
];

const EditPrompt = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  // Preview mode hook
  const { isPreviewMode, enterPreview, exitPreview } = usePromptPreview();

  // Dynamic metadata configuration
  const {
    data: promptTypes,
    isLoading: promptTypesLoading,
    error: promptTypesError,
    refetch: refetchPromptTypes,
  } = usePromptTypesConfig();

  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [promptText, setPromptText] = useState('');
  const [promptType, setPromptType] = useState<string>('NONE');
  const [contentFormat, setContentFormat] = useState<ContentFormat>('PlainText');
  const [pendingFormatChange, setPendingFormatChange] = useState<ContentFormat | null>(null);
  const [tags, setTags] = useState<string[]>([]);
  const [tagInput, setTagInput] = useState('');
  const [selectedPredefinedTag, setSelectedPredefinedTag] = useState<string>('');
  const [hasChanges, setHasChanges] = useState(false);
  const [showCancelConfirm, setShowCancelConfirm] = useState(false);

  // Fetch current prompt data
  const { data: prompt, isLoading } = useQuery({
    queryKey: ['prompt', id],
    queryFn: async () => {
      if (!id) throw new Error('No prompt ID provided');
      return await promptsApi.getById(id);
    },
    enabled: !!id,
  });

  // Pre-populate form when data loads
  useEffect(() => {
    if (prompt) {
      setTitle(prompt.title);
      setDescription(prompt.description || '');
      setPromptText(prompt.promptText);
      setPromptType(prompt.promptType || 'NONE');
      setContentFormat((prompt.contentFormat as ContentFormat) || 'PlainText');
      setTags(prompt.useCaseTags || []);
    }
  }, [prompt]);

  // Track changes
  useEffect(() => {
    if (prompt) {
      const originalPromptType = prompt.promptType || 'NONE';
      const originalContentFormat = (prompt.contentFormat as ContentFormat) || 'PlainText';
      const changed =
        title !== prompt.title ||
        description !== (prompt.description || '') ||
        promptText !== prompt.promptText ||
        promptType !== originalPromptType ||
        contentFormat !== originalContentFormat ||
        JSON.stringify(tags) !== JSON.stringify(prompt.useCaseTags || []);
      setHasChanges(changed);
    }
  }, [title, description, promptText, promptType, contentFormat, tags, prompt]);

  // Warn about unsaved changes when navigating away or closing browser
  useUnsavedChangesWarning({
    hasUnsavedChanges: hasChanges,
    message: 'You have unsaved changes to this prompt. Are you sure you want to leave?',
  });

  // Save mutation
  const saveMutation = useMutation({
    mutationFn: async () => {
      if (!id) throw new Error('No prompt ID');
      if (!title.trim() || !description.trim() || !promptText.trim()) {
        throw new Error('Title, description, and prompt text are required');
      }
      if (tags.length === 0) {
        throw new Error('Please add at least one use case tag');
      }

      return await promptsApi.update(id, {
        title: title.trim(),
        description: description.trim(),
        promptText: promptText.trim(),
        promptType: promptType && promptType !== 'NONE' ? promptType : undefined,
        useCaseTags: tags,
        contentFormat: contentFormat,
      });
    },
    onSuccess: (data) => {
      toast({ title: '✓ Prompt updated successfully!' });
      setHasChanges(false);
      navigate(`/prompt/${data.id}`);
    },
    onError: (error: any) => {
      const status = error?.response?.status;
      const detail = error?.response?.data?.detail || error.message;

      if (status === 401) {
        toast({
          title: 'Session expired',
          description: 'Your editing session has expired. Please submit a new prompt.',
          variant: 'destructive',
        });
      } else if (status === 403) {
        toast({
          title: 'Not authorized',
          description: 'You are not the owner of this prompt.',
          variant: 'destructive',
        });
      } else {
        toast({
          title: 'Failed to save changes',
          description: detail,
          variant: 'destructive',
        });
      }
    },
  });

  const handleSave = () => {
    saveMutation.mutate();
  };

  const handleCancel = () => {
    // FR-1 & FR-2: Check if there are unsaved changes
    if (hasChanges) {
      // FR-3: Show confirmation dialog if changes exist
      setShowCancelConfirm(true);
    } else {
      // FR-2: Navigate directly if no changes
      navigate(`/prompt/${id}`);
    }
  };

  const confirmCancelNavigation = () => {
    // FR-5: Navigate away after confirmation
    setShowCancelConfirm(false);
    navigate(`/prompt/${id}`);
  };

  const cancelCancelDialog = () => {
    // FR-6: Close dialog and stay on page
    setShowCancelConfirm(false);
  };

  const handleFormatChange = (newFormat: ContentFormat) => {
    // Show confirmation dialog if there's content and format is changing
    if (promptText.trim() && newFormat !== contentFormat) {
      setPendingFormatChange(newFormat);
    } else {
      setContentFormat(newFormat);
    }
  };

  const confirmFormatChange = () => {
    if (pendingFormatChange) {
      setContentFormat(pendingFormatChange);
      setPendingFormatChange(null);
    }
  };

  const cancelFormatChange = () => {
    setPendingFormatChange(null);
  };

  const addTag = () => {
    const tag = tagInput.trim();
    if (tag && !tags.includes(tag)) {
      setTags([...tags, tag]);
      setTagInput('');
    }
  };

  const removeTag = (tagToRemove: string) => {
    setTags(tags.filter((tag) => tag !== tagToRemove));
  };

  const addPredefinedTag = (tag: string) => {
    if (tag && !tags.includes(tag)) {
      setTags([...tags, tag]);
      setSelectedPredefinedTag('');
    }
  };

  if (isLoading) {
    return (
      <PageLayout showSubmitButton={false}>
        <div className="max-w-3xl mx-auto space-y-6">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-32 w-full" />
          <Skeleton className="h-64 w-full" />
        </div>
      </PageLayout>
    );
  }

  if (!prompt) {
    return (
      <PageLayout>
        <div className="flex items-center justify-center min-h-[50vh]">
          <div className="text-center">
            <h2 className="text-2xl font-bold mb-4">Prompt not found</h2>
            <Link to="/">
              <Button>Back to Home</Button>
            </Link>
          </div>
        </div>
      </PageLayout>
    );
  }

  const titleCharsRemaining = 200 - title.length;
  const promptCharsRemaining = 10000 - promptText.length;

  return (
    <PageLayout showSubmitButton={false} className="py-0">
      <div className="max-w-3xl mx-auto py-8">
        <Link to={`/prompt/${id}`}>
          <Button variant="ghost" size="sm" className="gap-2 mb-6">
            <ArrowLeft className="w-4 h-4" />
            Back
          </Button>
        </Link>

        {/* Modern Minimal Form Container */}
        <div className="space-y-8">
          <div className="pb-6 border-b border-border/50">
            <h1 className="text-3xl font-bold text-foreground">Edit Your Prompt</h1>
            <p className="text-muted-foreground mt-2">
              Update your prompt details and configuration
            </p>
          </div>

          {hasChanges && (
            <Alert className="border-yellow-500 bg-yellow-50 dark:bg-yellow-900/10">
              <AlertCircle className="h-4 w-4 text-yellow-600 dark:text-yellow-500" />
              <AlertDescription className="text-yellow-800 dark:text-yellow-200">
                You have unsaved changes
              </AlertDescription>
            </Alert>
          )}

          <div className="space-y-6">
            {/* Basic Information Section */}
            <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
              <h2 className="text-lg font-semibold text-foreground">Basic Information</h2>

              {/* Title */}
              <div>
                <label htmlFor="title" className="block text-sm font-medium mb-2">
                  Title <span className="text-destructive">*</span>
                </label>
                <Input
                  id="title"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  placeholder="e.g., Generate Unit Tests for C# Controllers"
                  maxLength={200}
                  className="text-base"
                />
                <p
                  className={`text-sm mt-1 ${titleCharsRemaining < 20 ? 'text-destructive' : 'text-muted-foreground'}`}
                >
                  {titleCharsRemaining} characters remaining
                </p>
              </div>

              {/* Description */}
              <div>
                <label htmlFor="description" className="block text-sm font-medium mb-2">
                  Description <span className="text-destructive">*</span>
                </label>
                <Textarea
                  id="description"
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="Brief overview of what this prompt does and when to use it"
                  rows={3}
                  maxLength={1000}
                  className="resize-none text-base"
                />
              </div>

              {/* Content Format Toggle - SPEC-029 Phase 5 */}
              <FormatToggle
                value={contentFormat}
                onChange={handleFormatChange}
                disabled={saveMutation.isPending}
              />

              {/* Prompt Text */}
              <div>
                <label htmlFor="promptText" className="block text-sm font-medium mb-2">
                  Prompt Text <span className="text-destructive">*</span>
                </label>
                <Textarea
                  id="promptText"
                  value={promptText}
                  onChange={(e) => setPromptText(e.target.value)}
                  placeholder="Enter your complete prompt here..."
                  rows={12}
                  maxLength={10000}
                  className="resize-none font-mono text-sm leading-relaxed"
                />
                <div className="flex items-center justify-between text-sm mt-1">
                  <span
                    className={`${
                      promptText.length < 10
                        ? 'text-destructive font-medium'
                        : promptText.length >= 10
                          ? 'text-green-600 dark:text-green-500'
                          : 'text-muted-foreground'
                    }`}
                  >
                    {promptText.length < 10
                      ? `${10 - promptText.length} more character${10 - promptText.length !== 1 ? 's' : ''} required`
                      : `✓ ${promptText.length} characters`}
                  </span>
                  <span
                    className={`${
                      promptCharsRemaining < 500
                        ? 'text-yellow-600 dark:text-yellow-500'
                        : 'text-muted-foreground'
                    }`}
                  >
                    {promptCharsRemaining.toLocaleString()} remaining
                  </span>
                </div>
              </div>
            </div>

            {/* Tags Section */}
            <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
              <h2 className="text-lg font-semibold text-foreground">Tags</h2>

              <div>
                <label className="block text-sm font-medium mb-2 text-foreground">
                  Add Tags <span className="text-destructive">*</span>
                </label>
                <p className="text-sm text-muted-foreground mb-3">
                  Tag your prompt to help others find it
                </p>

                {/* Predefined Tags Dropdown */}
                <div className="mb-3">
                  <Select
                    value={selectedPredefinedTag}
                    onValueChange={(value) => {
                      addPredefinedTag(value);
                    }}
                  >
                    <SelectTrigger className="w-full">
                      <SelectValue placeholder="Select from common tags..." />
                    </SelectTrigger>
                    <SelectContent>
                      {PREDEFINED_TAGS.filter((tag) => !tags.includes(tag))
                        .sort()
                        .map((tag) => (
                          <SelectItem key={tag} value={tag}>
                            {tag}
                          </SelectItem>
                        ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Custom Tag Input */}
                <div className="flex gap-2 mb-3">
                  <Input
                    placeholder="Or add a custom tag..."
                    value={tagInput}
                    onChange={(e) => setTagInput(e.target.value)}
                    onKeyPress={(e) => {
                      if (e.key === 'Enter') {
                        e.preventDefault();
                        addTag();
                      }
                    }}
                  />
                  <Button type="button" onClick={addTag} variant="secondary" size="icon">
                    <Plus className="w-4 h-4" />
                  </Button>
                </div>

                {/* Selected Tags Display */}
                {tags.length > 0 && (
                  <div className="flex flex-wrap gap-2">
                    {tags.map((tag) => (
                      <Badge key={tag} variant="secondary" className="gap-1 pl-3 pr-2 py-1">
                        {tag}
                        <button
                          onClick={() => removeTag(tag)}
                          className="ml-1 hover:text-destructive transition-colors"
                        >
                          <X className="w-3 h-3" />
                        </button>
                      </Badge>
                    ))}
                  </div>
                )}
              </div>
            </div>

            {/* Configuration Section */}
            <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
              <h2 className="text-lg font-semibold text-foreground">Configuration</h2>

              {/* Prompt Type */}
              <div>
                <p className="text-sm text-muted-foreground mb-3">
                  Categorize your prompt by its primary purpose
                </p>
                <MetadataSelect
                  label="Prompt Type (Optional)"
                  value={promptType === 'NONE' ? '' : promptType}
                  onChange={(value) => setPromptType(value || 'NONE')}
                  options={
                    promptTypes?.map((type) => ({
                      name: type.name,
                      displayName: type.displayName,
                      icon: type.icon,
                    })) || []
                  }
                  isLoading={promptTypesLoading}
                  error={promptTypesError}
                  onRetry={refetchPromptTypes}
                  placeholder="Select a prompt type..."
                  showArchivedOptions={true}
                  currentArchivedValue={
                    promptType && promptType !== 'NONE'
                      ? isMetadataArchived(promptType, promptTypes || [])
                        ? promptType
                        : undefined
                      : undefined
                  }
                />
              </div>
            </div>

            {/* Action Buttons */}
            <div className="flex gap-3 pt-2">
              <Button
                onClick={handleSave}
                disabled={
                  !hasChanges ||
                  saveMutation.isPending ||
                  !title.trim() ||
                  !description.trim() ||
                  !promptText.trim()
                }
                className="gap-2"
              >
                <Save className="w-4 h-4" />
                {saveMutation.isPending ? 'Saving...' : 'Save Changes'}
              </Button>
              <Button
                variant="outline"
                onClick={handleCancel}
                disabled={saveMutation.isPending || !!pendingFormatChange}
              >
                Cancel
              </Button>
            </div>
          </div>
        </div>
      </div>

      {/* Cancel Confirmation Dialog - CS-41234 */}
      <AlertDialog open={showCancelConfirm} onOpenChange={(open) => !open && cancelCancelDialog()}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Discard unsaved changes?</AlertDialogTitle>
            <AlertDialogDescription>
              You have unsaved changes. If you leave now, your changes will be lost.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel onClick={cancelCancelDialog}>
              Stay and Continue Editing
            </AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmCancelNavigation}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Discard Changes
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>

      {/* Format Change Confirmation Dialog - SPEC-029 Phase 5 */}
      <AlertDialog
        open={!!pendingFormatChange}
        onOpenChange={(open) => !open && cancelFormatChange()}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Change Content Format?</AlertDialogTitle>
            <AlertDialogDescription>
              You're about to change the content format from {contentFormat} to{' '}
              {pendingFormatChange}.
              {pendingFormatChange === 'Markdown'
                ? ' Your existing text will be preserved, but you may need to add markdown formatting.'
                : ' Any markdown formatting will be rendered as plain text.'}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel onClick={cancelFormatChange}>Cancel</AlertDialogCancel>
            <AlertDialogAction onClick={confirmFormatChange}>Change Format</AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </PageLayout>
  );
};

export default EditPrompt;
