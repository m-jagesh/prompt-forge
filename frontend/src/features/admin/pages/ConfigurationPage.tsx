import { useAuth } from '@core/contexts/AuthContext';
import { Button } from '@shared/ui/button';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { Plus } from 'lucide-react';
import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { CreateAiModelModal } from '../components/configuration/CreateAiModelModal';
import { CreateProgrammingLanguageModal } from '../components/configuration/CreateProgrammingLanguageModal';
import { CreatePromptTypeModal } from '../components/configuration/CreatePromptTypeModal';
import { DeactivateConfirmDialog } from '../components/configuration/DeactivateConfirmDialog';
import { EditAiModelModal } from '../components/configuration/EditAiModelModal';
import { EditProgrammingLanguageModal } from '../components/configuration/EditProgrammingLanguageModal';
import { EditPromptTypeModal } from '../components/configuration/EditPromptTypeModal';
import {
  MetadataConfigItem,
  MetadataConfigTable,
} from '../components/configuration/MetadataConfigTable';
import {
  useAiModels,
  useCreateAiModel,
  useCreateProgrammingLanguage,
  useCreatePromptType,
  useDeactivateAiModel,
  useDeactivateProgrammingLanguage,
  useDeactivatePromptType,
  useProgrammingLanguages,
  usePromptTypes,
  useReactivateAiModel,
  useReactivateProgrammingLanguage,
  useReactivatePromptType,
  useReorderAiModels,
  useReorderProgrammingLanguages,
  useReorderPromptTypes,
  useUpdateAiModel,
  useUpdateProgrammingLanguage,
  useUpdatePromptType,
} from '../hooks/useMetadataConfig';

type MetadataType = 'prompt-types' | 'ai-models' | 'programming-languages';

export const ConfigurationPage: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuth();

  // Check authorization
  React.useEffect(() => {
    if (user && !user.roles?.includes('Admin')) {
      navigate('/admin');
    }
  }, [user, navigate]);

  const [activeTab, setActiveTab] = useState<MetadataType>('prompt-types');

  // Modal states
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [selectedItem, setSelectedItem] = useState<any>(null);

  // Prompt Types
  const { data: promptTypesData, isLoading: isLoadingPromptTypes } = usePromptTypes();
  const createPromptType = useCreatePromptType();
  const updatePromptType = useUpdatePromptType();
  const deactivatePromptType = useDeactivatePromptType();
  const reactivatePromptType = useReactivatePromptType();
  const reorderPromptTypes = useReorderPromptTypes();

  // AI Models
  const { data: aiModelsData, isLoading: isLoadingAiModels } = useAiModels();
  const createAiModel = useCreateAiModel();
  const updateAiModel = useUpdateAiModel();
  const deactivateAiModel = useDeactivateAiModel();
  const reactivateAiModel = useReactivateAiModel();
  const reorderAiModels = useReorderAiModels();

  // Programming Languages
  const { data: programmingLanguagesData, isLoading: isLoadingProgrammingLanguages } =
    useProgrammingLanguages();
  const createProgrammingLanguage = useCreateProgrammingLanguage();
  const updateProgrammingLanguage = useUpdateProgrammingLanguage();
  const deactivateProgrammingLanguage = useDeactivateProgrammingLanguage();
  const reactivateProgrammingLanguage = useReactivateProgrammingLanguage();
  const reorderProgrammingLanguages = useReorderProgrammingLanguages();

  // Handlers for Prompt Types
  const handleCreatePromptType = async (data: any) => {
    await createPromptType.mutateAsync(data);
  };

  const handleUpdatePromptType = async (data: any) => {
    if (selectedItem) {
      await updatePromptType.mutateAsync({ id: selectedItem.id, request: data });
    }
  };

  const handleDeactivatePromptType = async () => {
    if (selectedItem) {
      await deactivatePromptType.mutateAsync({
        id: selectedItem.id,
        name: selectedItem.displayName,
      });
      setIsDeleteDialogOpen(false);
      setSelectedItem(null);
    }
  };

  const handleReorderPromptTypes = async (items: MetadataConfigItem[]) => {
    await reorderPromptTypes.mutateAsync(items.map((item) => item.id));
  };

  // Handlers for AI Models
  const handleCreateAiModel = async (data: any) => {
    await createAiModel.mutateAsync(data);
  };

  const handleUpdateAiModel = async (data: any) => {
    if (selectedItem) {
      await updateAiModel.mutateAsync({ id: selectedItem.id, request: data });
    }
  };

  const handleDeactivateAiModel = async () => {
    if (selectedItem) {
      await deactivateAiModel.mutateAsync({
        id: selectedItem.id,
        name: selectedItem.displayName,
      });
      setIsDeleteDialogOpen(false);
      setSelectedItem(null);
    }
  };

  const handleReorderAiModels = async (items: MetadataConfigItem[]) => {
    await reorderAiModels.mutateAsync(items.map((item) => item.id));
  };

  // Handlers for Programming Languages
  const handleCreateProgrammingLanguage = async (data: any) => {
    await createProgrammingLanguage.mutateAsync(data);
  };

  const handleUpdateProgrammingLanguage = async (data: any) => {
    if (selectedItem) {
      await updateProgrammingLanguage.mutateAsync({ id: selectedItem.id, request: data });
    }
  };

  const handleDeactivateProgrammingLanguage = async () => {
    if (selectedItem) {
      await deactivateProgrammingLanguage.mutateAsync({
        id: selectedItem.id,
        name: selectedItem.displayName,
      });
      setIsDeleteDialogOpen(false);
      setSelectedItem(null);
    }
  };

  const handleReorderProgrammingLanguages = async (items: MetadataConfigItem[]) => {
    await reorderProgrammingLanguages.mutateAsync(items.map((item) => item.id));
  };

  // Generic handlers
  const handleToggleActive = async (id: string, isActive: boolean) => {
    if (activeTab === 'prompt-types') {
      const item = promptTypesData?.items.find((i) => i.id === id);
      if (!item) return;

      if (isActive) {
        // Reactivate
        await reactivatePromptType.mutateAsync({
          id,
          name: item.displayName,
        });
      } else {
        // Deactivate
        await deactivatePromptType.mutateAsync({
          id,
          name: item.displayName,
        });
      }
    } else if (activeTab === 'ai-models') {
      const item = aiModelsData?.items.find((i) => i.id === id);
      if (!item) return;

      if (isActive) {
        // Reactivate
        await reactivateAiModel.mutateAsync({
          id,
          name: item.displayName,
        });
      } else {
        // Deactivate
        await deactivateAiModel.mutateAsync({
          id,
          name: item.displayName,
        });
      }
    } else {
      const item = programmingLanguagesData?.items.find((i) => i.id === id);
      if (!item) return;

      if (isActive) {
        // Reactivate
        await reactivateProgrammingLanguage.mutateAsync({
          id,
          name: item.displayName,
        });
      } else {
        // Deactivate
        await deactivateProgrammingLanguage.mutateAsync({
          id,
          name: item.displayName,
        });
      }
    }
  };

  const handleEdit = (item: MetadataConfigItem) => {
    setSelectedItem(item);
    setIsEditModalOpen(true);
  };

  const handleDelete = (item: MetadataConfigItem) => {
    setSelectedItem(item);
    setIsDeleteDialogOpen(true);
  };

  const handleCreate = () => {
    setIsCreateModalOpen(true);
  };

  // Transform data for table
  const transformToTableData = (items: any[]): MetadataConfigItem[] => {
    return items.map((item) => ({
      id: item.id,
      name: item.name,
      displayName: item.displayName,
      icon: item.iconEmoji,
      isActive: item.isActive,
      sortOrder: item.sortOrder,
      usageCount: item.usageCount,
    }));
  };

  return (
    <div className="container mx-auto py-6 space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Configuration Management</h1>
          <p className="text-muted-foreground">
            Manage prompt types, AI models, and programming languages
          </p>
        </div>
      </div>

      <Tabs value={activeTab} onValueChange={(value) => setActiveTab(value as MetadataType)}>
        <TabsList className="grid w-full grid-cols-3">
          <TabsTrigger value="prompt-types">Prompt Types</TabsTrigger>
          <TabsTrigger value="ai-models">AI Models</TabsTrigger>
          <TabsTrigger value="programming-languages">Programming Languages</TabsTrigger>
        </TabsList>

        <TabsContent value="prompt-types" className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-2xl font-semibold">Prompt Types</h2>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add New
            </Button>
          </div>
          <MetadataConfigTable
            data={transformToTableData(promptTypesData?.items || [])}
            onEdit={handleEdit}
            onDelete={handleDelete}
            onToggleActive={handleToggleActive}
            onReorder={handleReorderPromptTypes}
            isLoading={isLoadingPromptTypes}
            emptyMessage="No prompt types found. Create one to get started."
            showIcon={true}
          />
        </TabsContent>

        <TabsContent value="ai-models" className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-2xl font-semibold">AI Models</h2>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add New
            </Button>
          </div>
          <MetadataConfigTable
            data={transformToTableData(aiModelsData?.items || [])}
            onEdit={handleEdit}
            onDelete={handleDelete}
            onToggleActive={handleToggleActive}
            onReorder={handleReorderAiModels}
            isLoading={isLoadingAiModels}
            emptyMessage="No AI models found. Create one to get started."
            showIcon={false}
          />
        </TabsContent>

        <TabsContent value="programming-languages" className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-2xl font-semibold">Programming Languages</h2>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add New
            </Button>
          </div>
          <MetadataConfigTable
            data={transformToTableData(programmingLanguagesData?.items || [])}
            onEdit={handleEdit}
            onDelete={handleDelete}
            onToggleActive={handleToggleActive}
            onReorder={handleReorderProgrammingLanguages}
            isLoading={isLoadingProgrammingLanguages}
            emptyMessage="No programming languages found. Create one to get started."
            showIcon={false}
          />
        </TabsContent>
      </Tabs>

      {/* Modals */}
      {activeTab === 'prompt-types' && (
        <>
          <CreatePromptTypeModal
            isOpen={isCreateModalOpen}
            onClose={() => setIsCreateModalOpen(false)}
            onSubmit={handleCreatePromptType}
            isSubmitting={createPromptType.isPending}
          />
          <EditPromptTypeModal
            isOpen={isEditModalOpen}
            onClose={() => setIsEditModalOpen(false)}
            onSubmit={handleUpdatePromptType}
            item={selectedItem}
            isSubmitting={updatePromptType.isPending}
          />
        </>
      )}

      {activeTab === 'ai-models' && (
        <>
          <CreateAiModelModal
            isOpen={isCreateModalOpen}
            onClose={() => setIsCreateModalOpen(false)}
            onSubmit={handleCreateAiModel}
            isSubmitting={createAiModel.isPending}
          />
          <EditAiModelModal
            isOpen={isEditModalOpen}
            onClose={() => setIsEditModalOpen(false)}
            onSubmit={handleUpdateAiModel}
            item={selectedItem}
            isSubmitting={updateAiModel.isPending}
          />
        </>
      )}

      {activeTab === 'programming-languages' && (
        <>
          <CreateProgrammingLanguageModal
            isOpen={isCreateModalOpen}
            onClose={() => setIsCreateModalOpen(false)}
            onSubmit={handleCreateProgrammingLanguage}
            isSubmitting={createProgrammingLanguage.isPending}
          />
          <EditProgrammingLanguageModal
            isOpen={isEditModalOpen}
            onClose={() => setIsEditModalOpen(false)}
            onSubmit={handleUpdateProgrammingLanguage}
            item={selectedItem}
            isSubmitting={updateProgrammingLanguage.isPending}
          />
        </>
      )}

      <DeactivateConfirmDialog
        isOpen={isDeleteDialogOpen}
        onClose={() => {
          setIsDeleteDialogOpen(false);
          setSelectedItem(null);
        }}
        onConfirm={
          activeTab === 'prompt-types'
            ? handleDeactivatePromptType
            : activeTab === 'ai-models'
              ? handleDeactivateAiModel
              : handleDeactivateProgrammingLanguage
        }
        itemName={selectedItem?.displayName || ''}
        usageCount={selectedItem?.usageCount || 0}
        isDeactivating={
          activeTab === 'prompt-types'
            ? deactivatePromptType.isPending
            : activeTab === 'ai-models'
              ? deactivateAiModel.isPending
              : deactivateProgrammingLanguage.isPending
        }
      />
    </div>
  );
};
