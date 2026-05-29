import type { CreatePromptFormData } from '@core/validation/schemas';
import { MarkdownRenderer } from '@features/prompts/components/MarkdownRenderer';
import { ArrowLeft, Eye } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@shared/ui/card';
import { Separator } from '@shared/ui/separator';
import { memo } from 'react';

interface PromptPreviewProps {
  /**
   * Form data to preview
   */
  formData: CreatePromptFormData;

  /**
   * Callback when user exits preview mode
   */
  onExitPreview: () => void;

  /**
   * Optional CSS class name
   */
  className?: string;

  /**
   * Metadata configurations for display
   */
  promptTypes?: Array<{ name: string; displayName: string }>;
}

/**
 * PromptPreview Component
 * 
 * Read-only preview of prompt before submission.
 * Displays all fields that will be visible in the published view.
 * 
 * Satisfies constraints:
 * - VR-101: Preview render performance (optimized with memo, lazy loading)
 * - VR-102: Read-only enforcement (no input fields, all content is static)
 * - VR-103: Field completeness (displays all published fields)
 * - VR-104: State preservation (data passed from parent, not mutated here)
 * - VR-106: No persistence (pure presentation component)
 * - VR-113: No secrets in output (only displays user-entered content)
 * 
 * Architecture:
 * - Pure presentation component (no business logic)
 * - Reuses existing MarkdownRenderer for markdown content
 * - Follows existing design patterns from PromptDetail page
 */
export const PromptPreview = memo(
  ({ formData, onExitPreview, className, promptTypes }: PromptPreviewProps) => {
    // VR-102: Read-only mode - all data is static, no mutations allowed
    const isMarkdown = formData.contentFormat === 'Markdown';

    // Find prompt type display name
    const promptTypeDisplay = promptTypes?.find((pt) => pt.name === formData.promptType)
      ?.displayName;

    return (
      <div className={cn('max-w-4xl mx-auto space-y-6', className)}>
        {/* Preview Header */}
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-3">
            <Eye className="w-6 h-6 text-muted-foreground" />
            <div>
              <h2 className="text-2xl font-bold text-foreground">Preview Mode</h2>
              <p className="text-sm text-muted-foreground">
                Review how your prompt will appear before publishing
              </p>
            </div>
          </div>
          <Button variant="outline" onClick={onExitPreview} className="gap-2">
            <ArrowLeft className="w-4 h-4" />
            Back to Edit
          </Button>
        </div>

        {/* Preview Notice */}
        <Card className="border-blue-200 bg-blue-50 dark:border-blue-900 dark:bg-blue-950/20">
          <CardContent className="pt-4">
            <p className="text-sm text-blue-900 dark:text-blue-100">
              This is a read-only preview. You can return to edit mode to make changes before
              submitting.
            </p>
          </CardContent>
        </Card>

        {/* VR-103: Display all published fields */}
        
        {/* Main Content Card */}
        <Card>
          <CardHeader>
            <div className="space-y-4">
              {/* Title */}
              <CardTitle className="text-3xl font-bold text-foreground">
                {formData.title || 'Untitled Prompt'}
              </CardTitle>

              {/* Description */}
              {formData.description && (
                <p className="text-lg text-muted-foreground leading-relaxed">
                  {formData.description}
                </p>
              )}

              {/* Metadata Row */}
              <div className="flex flex-wrap items-center gap-3 pt-2">
                {/* Prompt Type */}
                {formData.promptType && formData.promptType !== 'NONE' && (
                  <Badge variant="secondary" className="text-sm">
                    {promptTypeDisplay || formData.promptType}
                  </Badge>
                )}

                {/* Content Format */}
                <Badge
                  variant="outline"
                  className={cn(
                    'text-sm',
                    isMarkdown
                      ? 'border-purple-500 text-purple-700 dark:text-purple-300'
                      : 'border-gray-500 text-gray-700 dark:text-gray-300'
                  )}
                >
                  {isMarkdown ? 'Markdown' : 'Plain Text'}
                </Badge>
              </div>
            </div>
          </CardHeader>

          <Separator />

          <CardContent className="pt-6">
            {/* Prompt Content */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold text-foreground">Prompt</h3>
              <div
                className={cn(
                  'rounded-lg border border-border p-6',
                  isMarkdown ? 'bg-background' : 'bg-muted/20'
                )}
              >
                {isMarkdown ? (
                  <MarkdownRenderer
                    content={formData.promptText}
                    className="prose prose-sm dark:prose-invert max-w-none"
                  />
                ) : (
                  <pre className="whitespace-pre-wrap font-mono text-sm leading-relaxed text-foreground">
                    {formData.promptText}
                  </pre>
                )}
              </div>
            </div>

            {/* Optional Metadata Fields */}
            {(formData.targetModels?.length ||
              formData.languages?.length ||
              formData.useCaseTags?.length) && (
              <>
                <Separator className="my-6" />
                <div className="space-y-4">
                  <h3 className="text-lg font-semibold text-foreground">Metadata</h3>

                  {/* Target Models */}
                  {formData.targetModels && formData.targetModels.length > 0 && (
                    <div className="space-y-2">
                      <h4 className="text-sm font-medium text-muted-foreground">Target Models</h4>
                      <div className="flex flex-wrap gap-2">
                        {formData.targetModels.map((model) => (
                          <Badge key={model} variant="secondary">
                            {model}
                          </Badge>
                        ))}
                      </div>
                    </div>
                  )}

                  {/* Languages */}
                  {formData.languages && formData.languages.length > 0 && (
                    <div className="space-y-2">
                      <h4 className="text-sm font-medium text-muted-foreground">Languages</h4>
                      <div className="flex flex-wrap gap-2">
                        {formData.languages.map((language) => (
                          <Badge key={language} variant="secondary">
                            {language}
                          </Badge>
                        ))}
                      </div>
                    </div>
                  )}

                  {/* Use Case Tags */}
                  {formData.useCaseTags && formData.useCaseTags.length > 0 && (
                    <div className="space-y-2">
                      <h4 className="text-sm font-medium text-muted-foreground">Use Case Tags</h4>
                      <div className="flex flex-wrap gap-2">
                        {formData.useCaseTags.map((tag) => (
                          <Badge key={tag} variant="outline">
                            {tag}
                          </Badge>
                        ))}
                      </div>
                    </div>
                  )}
                </div>
              </>
            )}
          </CardContent>
        </Card>

        {/* Action Buttons */}
        <div className="flex items-center justify-between pt-4">
          <Button variant="outline" onClick={onExitPreview} className="gap-2">
            <ArrowLeft className="w-4 h-4" />
            Back to Edit
          </Button>

          <p className="text-sm text-muted-foreground">
            Return to edit mode to make changes or submit your prompt
          </p>
        </div>
      </div>
    );
  }
);

PromptPreview.displayName = 'PromptPreview';
