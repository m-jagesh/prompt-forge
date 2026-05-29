import { AiModelConfigResponse } from '@core/api/v2/metadataConfig';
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

const editAiModelSchema = z.object({
  displayName: z
    .string()
    .min(1, 'Display name is required')
    .max(150, 'Display name must be 150 characters or less'),
});

type EditAiModelFormValues = z.infer<typeof editAiModelSchema>;

interface EditAiModelModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: EditAiModelFormValues) => Promise<void>;
  item: AiModelConfigResponse | null;
  isSubmitting?: boolean;
}

export const EditAiModelModal: React.FC<EditAiModelModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  item,
  isSubmitting = false,
}) => {
  const form = useForm<EditAiModelFormValues>({
    resolver: zodResolver(editAiModelSchema),
    defaultValues: {
      displayName: '',
    },
  });

  useEffect(() => {
    if (item) {
      form.reset({
        displayName: item.displayName,
      });
    }
  }, [item, form]);

  const handleSubmit = async (data: EditAiModelFormValues) => {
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
          <DialogTitle>Edit AI Model</DialogTitle>
          <DialogDescription>
            Update the AI model details. Name cannot be changed.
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
