import { promptsApi } from '@core/api';
import { createPromptSchema, type CreatePromptFormData } from '@core/validation/schemas';
import { FormatToggle, type ContentFormat } from '@features/prompts/components/FormatToggle';
import { PromptPreview } from '@features/prompts/components/PromptPreview';
import {
    useContentCreationAllowed,
    useContentCreationBlockedReason,
} from '@features/prompts/hooks/useContentCreationAllowed';
import { usePromptPreview } from '@features/prompts/hooks/usePromptPreview';
import { zodResolver } from '@hookform/resolvers/zod';
import { MetadataSelect, PageLayout } from '@shared/components';
import { toast } from '@shared/hooks/use-toast';
import { usePromptTypesConfig } from '@shared/hooks/useMetadataConfig';
import { ArrowLeft, Eye, Plus, X } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Form, FormControl, FormField, FormItem, FormLabel, FormMessage } from '@shared/ui/form';
import { Input } from '@shared/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Textarea } from '@shared/ui/textarea';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from 'react-router-dom';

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

const SubmitPrompt = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const canCreateContent = useContentCreationAllowed();
  const blockedReason = useContentCreationBlockedReason();

  // Preview mode hook
  const { isPreviewMode, enterPreview, exitPreview } = usePromptPreview();

  // Dynamic metadata configuration
  const {
    data: promptTypes,
    isLoading: promptTypesLoading,
    error: promptTypesError,
    refetch: refetchPromptTypes,
  } = usePromptTypesConfig();

  // Tag management state (kept separate from react-hook-form for simplicity)
  const [tagInput, setTagInput] = useState('');
  const [selectedPredefinedTag, setSelectedPredefinedTag] = useState<string>('');

  // Initialize react-hook-form with existing createPromptSchema
  const form = useForm<CreatePromptFormData>({
    resolver: zodResolver(createPromptSchema),
    mode: 'onBlur',
    defaultValues: {
      title: '',
      description: '',
      promptText: '',
      promptType: '',
      targetModels: [],
      languages: [],
      useCaseTags: [],
      contentFormat: 'PlainText',
    },
  });

  const tags = form.watch('useCaseTags');

  // Redirect admins/moderators to home page
  useEffect(() => {
    if (!canCreateContent) {
      toast({
        title: 'Content Creation Restricted',
        description: blockedReason,
        variant: 'destructive',
      });
      navigate('/');
    }
  }, [canCreateContent, blockedReason, navigate]);

  const submitMutation = useMutation({
    mutationFn: async (formData: CreatePromptFormData) => {
      const data = await promptsApi.create({
        title: formData.title,
        description: formData.description || undefined,
        promptText: formData.promptText,
        promptType: formData.promptType || undefined,
        targetModels:
          formData.targetModels && formData.targetModels.length > 0
            ? formData.targetModels
            : undefined,
        languages:
          formData.languages && formData.languages.length > 0 ? formData.languages : undefined,
        useCaseTags: formData.useCaseTags,
        contentFormat: formData.contentFormat,
      });
      return data;
    },
    onSuccess: (data) => {
      // Guard against missing ID (defensive programming)
      if (!data?.id) {
        toast({
          title: 'Error',
          description: 'Failed to get prompt ID from server',
          variant: 'destructive',
        });
        return;
      }

      toast({ title: 'Prompt submitted successfully!' });

      // Invalidate my-prompts cache to show new prompt in user's list
      // Use queryKey pattern that matches all sort modes: ['my-prompts', userId, sortMode]
      queryClient.invalidateQueries({ queryKey: ['my-prompts'] });

      // Also invalidate home page prompts cache
      queryClient.invalidateQueries({ queryKey: ['prompts'] });

      // Replace history entry to prevent back button from returning to empty form
      // This ensures back button goes to the page before /submit, not /submit itself
      navigate(`/prompt/${data.id}`, { replace: true });
    },
    onError: (error: Error) => {
      toast({
        title: 'Failed to submit prompt',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  const handleSubmit = form.handleSubmit((data) => {
    submitMutation.mutate(data);
  });

  const handlePreview = async () => {
    // Get current form data
    const formData = form.getValues();

    // Validate and enter preview mode
    const success = await enterPreview(formData, async () => {
      // Trigger validation
      return await form.trigger();
    });

    if (!success) {
      toast({
        title: 'Cannot preview',
        description: 'Please fix all validation errors before previewing',
        variant: 'destructive',
      });
    }
  };

  const addTag = () => {
    const tag = tagInput.trim();
    if (tag && !tags.includes(tag)) {
      const newTags = [...tags, tag];
      form.setValue('useCaseTags', newTags, { shouldValidate: true });
      setTagInput('');
    }
  };

  const removeTag = (tagToRemove: string) => {
    const newTags = tags.filter((tag) => tag !== tagToRemove);
    form.setValue('useCaseTags', newTags, { shouldValidate: true });
  };

  const addPredefinedTag = (tag: string) => {
    if (tag && !tags.includes(tag)) {
      const newTags = [...tags, tag];
      form.setValue('useCaseTags', newTags, { shouldValidate: true });
      setSelectedPredefinedTag(''); // Reset selection
    }
  };

  return (
    <PageLayout showSubmitButton={false} className="py-0">
      <div className="max-w-3xl mx-auto py-8">
        <Link to="/">
          <Button variant="ghost" size="sm" className="gap-2 mb-6">
            <ArrowLeft className="w-4 h-4" />
            Back
          </Button>
        </Link>

        {/* Conditionally render either preview or form */}
        {isPreviewMode ? (
          <PromptPreview
            formData={form.getValues()}
            onExitPreview={exitPreview}
            promptTypes={promptTypes?.map((pt) => ({
              name: pt.name,
              displayName: pt.displayName,
            }))}
          />
        ) : (
          /* Modern Minimal Form Container */
          <div className="space-y-8">
            <div className="pb-6 border-b border-border/50">
              <h1 className="text-3xl font-bold text-foreground">Submit a Prompt</h1>
              <p className="text-muted-foreground mt-2">Share your AI prompt with the community</p>
            </div>

            <Form {...form}>
              <form onSubmit={handleSubmit} className="space-y-6">
              {/* Basic Information Section */}
              <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
                <h2 className="text-lg font-semibold text-foreground">Basic Information</h2>

                <FormField
                  control={form.control}
                  name="title"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>
                        Title <span className="text-destructive">*</span>
                      </FormLabel>
                      <FormControl>
                        <Input
                          placeholder="e.g., Generate Unit Tests for C# Class"
                          {...field}
                          disabled={submitMutation.isPending}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <FormField
                  control={form.control}
                  name="description"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>
                        Description <span className="text-destructive">*</span>
                      </FormLabel>
                      <FormControl>
                        <Textarea
                          placeholder="Brief description of what this prompt does..."
                          rows={3}
                          {...field}
                          disabled={submitMutation.isPending}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                {/* Content Format Toggle - SPEC-029 Phase 5 */}
                <FormField
                  control={form.control}
                  name="contentFormat"
                  render={({ field }) => (
                    <FormItem>
                      <FormControl>
                        <FormatToggle
                          value={field.value as ContentFormat}
                          onChange={(value) => field.onChange(value)}
                          disabled={submitMutation.isPending}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <FormField
                  control={form.control}
                  name="promptText"
                  render={({ field }) => {
                    const charCount = field.value?.length || 0;
                    const minChars = 10;
                    const maxChars = 10000;
                    const charsRemaining = maxChars - charCount;
                    const isUnderMinimum = charCount < minChars;
                    const isNearMax = charsRemaining < 500;

                    return (
                      <FormItem>
                        <FormLabel>
                          Prompt <span className="text-destructive">*</span>
                        </FormLabel>
                        <FormControl>
                          <Textarea
                            placeholder="Enter the full AI prompt here..."
                            rows={12}
                            className="font-mono text-sm bg-background"
                            {...field}
                            disabled={submitMutation.isPending}
                          />
                        </FormControl>
                        <div className="flex items-center justify-between text-sm mt-1">
                          <span
                            className={`${
                              isUnderMinimum
                                ? 'text-destructive font-medium'
                                : charCount >= minChars
                                  ? 'text-green-600 dark:text-green-500'
                                  : 'text-muted-foreground'
                            }`}
                          >
                            {isUnderMinimum
                              ? `${minChars - charCount} more character${minChars - charCount !== 1 ? 's' : ''} required`
                              : `✓ ${charCount} characters`}
                          </span>
                          <span
                            className={`${
                              isNearMax
                                ? 'text-yellow-600 dark:text-yellow-500'
                                : 'text-muted-foreground'
                            }`}
                          >
                            {charsRemaining.toLocaleString()} remaining
                          </span>
                        </div>
                        <FormMessage />
                      </FormItem>
                    );
                  }}
                />
              </div>

              {/* Tags Section */}
              <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
                <h2 className="text-lg font-semibold text-foreground">Tags</h2>

                <FormField
                  control={form.control}
                  name="useCaseTags"
                  render={() => (
                    <FormItem>
                      <FormLabel>
                        Add Tags <span className="text-destructive">*</span>
                      </FormLabel>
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
                          disabled={submitMutation.isPending}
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
                          disabled={submitMutation.isPending}
                        />
                        <Button
                          type="button"
                          onClick={addTag}
                          variant="secondary"
                          size="icon"
                          disabled={submitMutation.isPending}
                        >
                          <Plus className="w-4 h-4" />
                        </Button>
                      </div>

                      {/* Selected Tags Display */}
                      {tags.length > 0 && (
                        <div className="flex flex-wrap gap-2 mb-2">
                          {tags.map((tag) => (
                            <Badge key={tag} variant="secondary" className="gap-1 pl-3 pr-2 py-1">
                              {tag}
                              <button
                                type="button"
                                onClick={() => removeTag(tag)}
                                className="ml-1 hover:text-destructive transition-colors"
                                disabled={submitMutation.isPending}
                              >
                                <X className="w-3 h-3" />
                              </button>
                            </Badge>
                          ))}
                        </div>
                      )}

                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>

              {/* Configuration Section */}
              <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
                <h2 className="text-lg font-semibold text-foreground">Configuration</h2>

                {/* Prompt Type Dropdown */}
                <div>
                  <p className="text-sm text-muted-foreground mb-3">
                    Categorize your prompt by its primary purpose
                  </p>
                  <MetadataSelect
                    label="Prompt Type (Optional)"
                    value={form.watch('promptType') || ''}
                    onChange={(value) => form.setValue('promptType', value)}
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
                  />
                </div>
              </div>

              {/* Submit Actions */}
              <div className="flex gap-4 pt-2">
                <Button
                  type="button"
                  variant="outline"
                  size="lg"
                  onClick={handlePreview}
                  disabled={submitMutation.isPending}
                  className="gap-2"
                >
                  <Eye className="w-4 h-4" />
                  Preview
                </Button>
                <Button
                  type="submit"
                  disabled={submitMutation.isPending}
                  size="lg"
                  className="flex-1"
                >
                  {submitMutation.isPending ? 'Submitting...' : 'Submit Prompt'}
                </Button>
                <Button
                  type="button"
                  variant="outline"
                  size="lg"
                  onClick={() => navigate('/')}
                  disabled={submitMutation.isPending}
                >
                  Cancel
                </Button>
              </div>
            </form>
          </Form>
        </div>
        )}
      </div>
    </PageLayout>
  );
};

export default SubmitPrompt;
