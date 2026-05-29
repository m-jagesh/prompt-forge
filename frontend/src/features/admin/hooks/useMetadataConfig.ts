import {
  AiModelConfigResponse,
  aiModelsApi,
  CreateAiModelRequest,
  CreateProgrammingLanguageRequest,
  CreatePromptTypeRequest,
  MetadataConfigListResponse,
  ProgrammingLanguageConfigResponse,
  programmingLanguagesApi,
  PromptTypeConfigResponse,
  promptTypesApi,
  UpdateAiModelRequest,
  UpdateProgrammingLanguageRequest,
  UpdatePromptTypeRequest,
} from '@core/api/v2/metadataConfig';
import {
  useMutation,
  UseMutationResult,
  useQuery,
  useQueryClient,
  UseQueryResult,
} from '@tanstack/react-query';
import { toast } from 'sonner';

// Prompt Types Hooks
export const usePromptTypes = (
  activeOnly?: boolean
): UseQueryResult<MetadataConfigListResponse<PromptTypeConfigResponse>, Error> => {
  return useQuery({
    queryKey: ['admin', 'config', 'prompt-types', activeOnly],
    queryFn: () => promptTypesApi.getAll(activeOnly),
    staleTime: 60000, // 1 minute
  });
};

export const useCreatePromptType = (): UseMutationResult<
  PromptTypeConfigResponse,
  Error,
  CreatePromptTypeRequest
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: CreatePromptTypeRequest) => promptTypesApi.create(request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'prompt-types'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`Prompt Type '${data.displayName}' created successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to create prompt type: ${error.message}`);
    },
  });
};

export const useUpdatePromptType = (): UseMutationResult<
  PromptTypeConfigResponse,
  Error,
  { id: string; request: UpdatePromptTypeRequest }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, request }) => promptTypesApi.update(id, request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'prompt-types'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`Prompt Type '${data.displayName}' updated successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to update prompt type: ${error.message}`);
    },
  });
};

export const useDeactivatePromptType = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => promptTypesApi.deactivate(id),
    onMutate: async ({ id }) => {
      // Cancel any outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'prompt-types'] });

      // Snapshot the previous value
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<PromptTypeConfigResponse>
      >(['admin', 'config', 'prompt-types', undefined]);

      // Optimistically update to the new value
      queryClient.setQueryData<MetadataConfigListResponse<PromptTypeConfigResponse>>(
        ['admin', 'config', 'prompt-types', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: false } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Invalidate public metadata cache
      toast.success(`Prompt Type '${variables.name}' deactivated`);
    },
    onError: (error: Error, _variables, context) => {
      // Rollback on error
      if (context?.previousData) {
        queryClient.setQueryData(
          ['admin', 'config', 'prompt-types', undefined],
          context.previousData
        );
      }
      toast.error(`${error.message}`);
    },
  });
};

export const useReactivatePromptType = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => promptTypesApi.reactivate(id),
    onMutate: async ({ id }) => {
      // Cancel any outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'prompt-types'] });

      // Snapshot the previous value
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<PromptTypeConfigResponse>
      >(['admin', 'config', 'prompt-types', undefined]);

      // Optimistically update to the new value
      queryClient.setQueryData<MetadataConfigListResponse<PromptTypeConfigResponse>>(
        ['admin', 'config', 'prompt-types', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: true } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Invalidate public metadata cache
      toast.success(`Prompt Type '${variables.name}' reactivated`);
    },
    onError: (error: Error, _variables, context) => {
      // Rollback on error
      if (context?.previousData) {
        queryClient.setQueryData(
          ['admin', 'config', 'prompt-types', undefined],
          context.previousData
        );
      }
      toast.error(`Failed to reactivate prompt type: ${error.message}`);
    },
  });
};

export const useReorderPromptTypes = (): UseMutationResult<void, Error, string[]> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (ids: string[]) => promptTypesApi.reorder(ids),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'prompt-types'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success('Order updated successfully');
    },
    onError: (error: Error) => {
      toast.error(`Failed to reorder: ${error.message}`);
    },
  });
};

// AI Models Hooks
export const useAiModels = (
  activeOnly?: boolean
): UseQueryResult<MetadataConfigListResponse<AiModelConfigResponse>, Error> => {
  return useQuery({
    queryKey: ['admin', 'config', 'ai-models', activeOnly],
    queryFn: () => aiModelsApi.getAll(activeOnly),
    staleTime: 60000, // 1 minute
  });
};

export const useCreateAiModel = (): UseMutationResult<
  AiModelConfigResponse,
  Error,
  CreateAiModelRequest
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: CreateAiModelRequest) => aiModelsApi.create(request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'ai-models'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`AI Model '${data.displayName}' created successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to create AI model: ${error.message}`);
    },
  });
};

export const useUpdateAiModel = (): UseMutationResult<
  AiModelConfigResponse,
  Error,
  { id: string; request: UpdateAiModelRequest }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, request }) => aiModelsApi.update(id, request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'ai-models'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`AI Model '${data.displayName}' updated successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to update AI model: ${error.message}`);
    },
  });
};

export const useDeactivateAiModel = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => aiModelsApi.deactivate(id),
    onMutate: async ({ id }) => {
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'ai-models'] });
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<AiModelConfigResponse>
      >(['admin', 'config', 'ai-models', undefined]);

      queryClient.setQueryData<MetadataConfigListResponse<AiModelConfigResponse>>(
        ['admin', 'config', 'ai-models', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: false } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] });
      toast.success(`AI Model '${variables.name}' deactivated`);
    },
    onError: (error: Error, _variables, context) => {
      if (context?.previousData) {
        queryClient.setQueryData(['admin', 'config', 'ai-models', undefined], context.previousData);
      }
      toast.error(`${error.message}`);
    },
  });
};

export const useReactivateAiModel = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => aiModelsApi.reactivate(id),
    onMutate: async ({ id }) => {
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'ai-models'] });
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<AiModelConfigResponse>
      >(['admin', 'config', 'ai-models', undefined]);

      queryClient.setQueryData<MetadataConfigListResponse<AiModelConfigResponse>>(
        ['admin', 'config', 'ai-models', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: true } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] });
      toast.success(`AI Model '${variables.name}' reactivated`);
    },
    onError: (error: Error, _variables, context) => {
      if (context?.previousData) {
        queryClient.setQueryData(['admin', 'config', 'ai-models', undefined], context.previousData);
      }
      toast.error(`Failed to reactivate AI model: ${error.message}`);
    },
  });
};

export const useReorderAiModels = (): UseMutationResult<void, Error, string[]> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (ids: string[]) => aiModelsApi.reorder(ids),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'ai-models'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success('Order updated successfully');
    },
    onError: (error: Error) => {
      toast.error(`Failed to reorder: ${error.message}`);
    },
  });
};

// Programming Languages Hooks
export const useProgrammingLanguages = (
  activeOnly?: boolean
): UseQueryResult<MetadataConfigListResponse<ProgrammingLanguageConfigResponse>, Error> => {
  return useQuery({
    queryKey: ['admin', 'config', 'programming-languages', activeOnly],
    queryFn: () => programmingLanguagesApi.getAll(activeOnly),
    staleTime: 60000, // 1 minute
  });
};

export const useCreateProgrammingLanguage = (): UseMutationResult<
  ProgrammingLanguageConfigResponse,
  Error,
  CreateProgrammingLanguageRequest
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: CreateProgrammingLanguageRequest) =>
      programmingLanguagesApi.create(request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'programming-languages'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`Programming Language '${data.displayName}' created successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to create programming language: ${error.message}`);
    },
  });
};

export const useUpdateProgrammingLanguage = (): UseMutationResult<
  ProgrammingLanguageConfigResponse,
  Error,
  { id: string; request: UpdateProgrammingLanguageRequest }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, request }) => programmingLanguagesApi.update(id, request),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'programming-languages'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success(`Programming Language '${data.displayName}' updated successfully`);
    },
    onError: (error: Error) => {
      toast.error(`Failed to update programming language: ${error.message}`);
    },
  });
};

export const useDeactivateProgrammingLanguage = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => programmingLanguagesApi.deactivate(id),
    onMutate: async ({ id }) => {
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'programming-languages'] });
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<ProgrammingLanguageConfigResponse>
      >(['admin', 'config', 'programming-languages', undefined]);

      queryClient.setQueryData<MetadataConfigListResponse<ProgrammingLanguageConfigResponse>>(
        ['admin', 'config', 'programming-languages', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: false } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] });
      toast.success(`Programming Language '${variables.name}' deactivated`);
    },
    onError: (error: Error, _variables, context) => {
      if (context?.previousData) {
        queryClient.setQueryData(
          ['admin', 'config', 'programming-languages', undefined],
          context.previousData
        );
      }
      toast.error(`${error.message}`);
    },
  });
};

export const useReactivateProgrammingLanguage = (): UseMutationResult<
  void,
  Error,
  { id: string; name: string }
> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }) => programmingLanguagesApi.reactivate(id),
    onMutate: async ({ id }) => {
      await queryClient.cancelQueries({ queryKey: ['admin', 'config', 'programming-languages'] });
      const previousData = queryClient.getQueryData<
        MetadataConfigListResponse<ProgrammingLanguageConfigResponse>
      >(['admin', 'config', 'programming-languages', undefined]);

      queryClient.setQueryData<MetadataConfigListResponse<ProgrammingLanguageConfigResponse>>(
        ['admin', 'config', 'programming-languages', undefined],
        (old) => {
          if (!old) return old;
          return {
            ...old,
            items: old.items.map((item) => (item.id === id ? { ...item, isActive: true } : item)),
          };
        }
      );

      return { previousData };
    },
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['metadata'] });
      toast.success(`Programming Language '${variables.name}' reactivated`);
    },
    onError: (error: Error, _variables, context) => {
      if (context?.previousData) {
        queryClient.setQueryData(
          ['admin', 'config', 'programming-languages', undefined],
          context.previousData
        );
      }
      toast.error(`Failed to reactivate programming language: ${error.message}`);
    },
  });
};

export const useReorderProgrammingLanguages = (): UseMutationResult<void, Error, string[]> => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (ids: string[]) => programmingLanguagesApi.reorder(ids),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'config', 'programming-languages'] });
      queryClient.invalidateQueries({ queryKey: ['metadata'] }); // Also invalidate public metadata cache
      toast.success('Order updated successfully');
    },
    onError: (error: Error) => {
      toast.error(`Failed to reorder: ${error.message}`);
    },
  });
};
