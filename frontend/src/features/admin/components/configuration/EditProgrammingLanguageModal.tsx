import { ProgrammingLanguageConfigResponse } from '@core/api/v2/metadataConfig';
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

const editProgrammingLanguageSchema = z.object({
  displayName: z
    .string()
    .min(1, 'Display name is required')
    .max(100, 'Display name must be 100 characters or less'),
});

type EditProgrammingLanguageFormValues = z.infer<typeof editProgrammingLanguageSchema>;

interface EditProgrammingLanguageModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: EditProgrammingLanguageFormValues) => Promise<void>;
  item: ProgrammingLanguageConfigResponse | null;
  isSubmitting?: boolean;
}

export const EditProgrammingLanguageModal: React.FC<EditProgrammingLanguageModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  item,
  isSubmitting = false,
}) => {
  const form = useForm<EditProgrammingLanguageFormValues>({
    resolver: zodResolver(editProgrammingLanguageSchema),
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

  const handleSubmit = async (data: EditProgrammingLanguageFormValues) => {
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
          <DialogTitle>Edit Programming Language</DialogTitle>
          <DialogDescription>
            Update the programming language details. Name cannot be changed.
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
