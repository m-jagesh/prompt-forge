import { PromptTypeConfigResponse } from '@core/api/v2/metadataConfig';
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
import React, { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import * as z from 'zod';

const editPromptTypeSchema = z.object({
  displayName: z
    .string()
    .min(1, 'Display name is required')
    .max(100, 'Display name must be 100 characters or less'),
  iconEmoji: z.string().max(10, 'Icon must be 10 characters or less').optional(),
});

type EditPromptTypeFormValues = z.infer<typeof editPromptTypeSchema>;

interface EditPromptTypeModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: EditPromptTypeFormValues) => Promise<void>;
  item: PromptTypeConfigResponse | null;
  isSubmitting?: boolean;
}

export const EditPromptTypeModal: React.FC<EditPromptTypeModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  item,
  isSubmitting = false,
}) => {
  const form = useForm<EditPromptTypeFormValues>({
    resolver: zodResolver(editPromptTypeSchema),
    defaultValues: {
      displayName: '',
      iconEmoji: '',
    },
  });

  useEffect(() => {
    if (item) {
      form.reset({
        displayName: item.displayName,
        iconEmoji: item.iconEmoji || '',
      });
    }
  }, [item, form]);

  const handleSubmit = async (data: EditPromptTypeFormValues) => {
    try {
      await onSubmit(data);
      onClose();
    } catch (error) {
      logger.error('Form submission error:', error);
    }
  };

  return (
    <Dialog open={isOpen} onOpenChange={onClose}>
      <DialogContent className="sm:max-w-[500px]">
        <DialogHeader>
          <DialogTitle>Edit Prompt Type</DialogTitle>
          <DialogDescription>
            Update the prompt type details. Name cannot be changed.
          </DialogDescription>
        </DialogHeader>

        <Form {...form}>
          <form onSubmit={form.handleSubmit(handleSubmit)} className="space-y-4">
            <FormItem>
              <FormLabel>Name</FormLabel>
              <FormControl>
                <Input value={item?.name || ''} disabled />
              </FormControl>
              <FormMessage />
            </FormItem>

            <FormField
              control={form.control}
              name="displayName"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Display Name *</FormLabel>
                  <FormControl>
                    <Input {...field} disabled={isSubmitting} />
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
                    <Input {...field} disabled={isSubmitting} />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <DialogFooter>
              <Button type="button" variant="outline" onClick={onClose} disabled={isSubmitting}>
                Cancel
              </Button>
              <Button type="submit" disabled={isSubmitting}>
                {isSubmitting ? 'Updating...' : 'Update'}
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
};
