import { logger } from '@core/utils/logger';
import { zodResolver } from '@hookform/resolvers/zod';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Form, FormControl, FormField, FormItem, FormLabel, FormMessage } from '@shared/ui/form';
import { Input } from '@shared/ui/input';
import React from 'react';
import { useForm } from 'react-hook-form';
import * as z from 'zod';

const promptTypeSchema = z.object({
  name: z.string().min(1, 'Name is required').max(50, 'Name must be 50 characters or less'),
  displayName: z
    .string()
    .min(1, 'Display name is required')
    .max(100, 'Display name must be 100 characters or less'),
  iconEmoji: z.string().max(10, 'Icon must be 10 characters or less').optional(),
});

type PromptTypeFormValues = z.infer<typeof promptTypeSchema>;

interface CreatePromptTypeModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: PromptTypeFormValues) => Promise<void>;
  isSubmitting?: boolean;
}

export const CreatePromptTypeModal: React.FC<CreatePromptTypeModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  isSubmitting = false,
}) => {
  const form = useForm<PromptTypeFormValues>({
    resolver: zodResolver(promptTypeSchema),
    defaultValues: {
      name: '',
      displayName: '',
      iconEmoji: '',
    },
  });

  const handleSubmit = async (data: PromptTypeFormValues) => {
    try {
      await onSubmit(data);
      form.reset();
      onClose();
    } catch (error) {
      // Error handling is done in the mutation hook
      logger.error('Form submission error:', error);
    }
  };

  const handleClose = () => {
    form.reset();
    onClose();
  };

  return (
    <Dialog open={isOpen} onOpenChange={handleClose}>
      <DialogContent className="sm:max-w-[500px]">
        <DialogHeader>
          <DialogTitle>Create Prompt Type</DialogTitle>
          <DialogDescription>
            Add a new prompt type to the system. This will be available for use when creating
            prompts.
          </DialogDescription>
        </DialogHeader>

        <Form {...form}>
          <form onSubmit={form.handleSubmit(handleSubmit)} className="space-y-4">
            <FormField
              control={form.control}
              name="name"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Name *</FormLabel>
                  <FormControl>
                    <Input placeholder="e.g., coding, writing" {...field} disabled={isSubmitting} />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <FormField
              control={form.control}
              name="displayName"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Display Name *</FormLabel>
                  <FormControl>
                    <Input placeholder="e.g., Coding, Writing" {...field} disabled={isSubmitting} />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <FormField
              control={form.control}
              name="iconEmoji"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Icon Emoji (Optional)</FormLabel>
                  <FormControl>
                    <Input placeholder="e.g., 💻, ✍️" {...field} disabled={isSubmitting} />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <DialogFooter>
              <Button type="button" variant="outline" onClick={handleClose} disabled={isSubmitting}>
                Cancel
              </Button>
              <Button type="submit" disabled={isSubmitting}>
                {isSubmitting ? 'Creating...' : 'Create'}
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
};
