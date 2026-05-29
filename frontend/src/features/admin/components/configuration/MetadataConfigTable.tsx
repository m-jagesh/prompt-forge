import {
  closestCenter,
  DndContext,
  DragEndEvent,
  KeyboardSensor,
  PointerSensor,
  useSensor,
  useSensors,
} from '@dnd-kit/core';
import {
  arrayMove,
  SortableContext,
  sortableKeyboardCoordinates,
  useSortable,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Skeleton } from '@shared/ui/skeleton';
import { Switch } from '@shared/ui/switch';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { Edit, GripVertical, Package, Trash2 } from 'lucide-react';
import React, { useState } from 'react';

export interface MetadataConfigItem {
  id: string;
  name: string;
  displayName: string;
  icon?: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
}

interface MetadataConfigTableProps {
  data: MetadataConfigItem[];
  onEdit: (item: MetadataConfigItem) => void;
  onDelete: (item: MetadataConfigItem) => void;
  onToggleActive: (id: string, isActive: boolean) => void;
  onReorder: (items: MetadataConfigItem[]) => void;
  isLoading?: boolean;
  emptyMessage?: string;
  showIcon?: boolean;
}

interface SortableRowProps {
  item: MetadataConfigItem;
  onEdit: (item: MetadataConfigItem) => void;
  onDelete: (item: MetadataConfigItem) => void;
  onToggleActive: (id: string, isActive: boolean) => void;
  showIcon?: boolean;
}

const SortableRow: React.FC<SortableRowProps> = ({
  item,
  onEdit,
  onDelete,
  onToggleActive,
  showIcon = false,
}) => {
  const { attributes, listeners, setNodeRef, transform, transition, isDragging } = useSortable({
    id: item.id,
  });

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  };

  return (
    <TableRow ref={setNodeRef} style={style} className={isDragging ? 'bg-muted' : ''}>
      <TableCell className="w-12">
        <button
          className="cursor-grab active:cursor-grabbing text-muted-foreground hover:text-foreground"
          {...attributes}
          {...listeners}
        >
          <GripVertical className="h-5 w-5" />
        </button>
      </TableCell>
      <TableCell className="font-medium">{item.name}</TableCell>
      <TableCell>
        <div className="flex items-center gap-2">
          {showIcon && item.icon && <span className="text-xl">{item.icon}</span>}
          <span>{item.displayName}</span>
        </div>
      </TableCell>
      <TableCell>
        <Badge variant={item.isActive ? 'default' : 'secondary'}>
          {item.isActive ? 'Active' : 'Inactive'}
        </Badge>
      </TableCell>
      <TableCell className="text-center">{item.usageCount}</TableCell>
      <TableCell>
        <div className="flex items-center gap-2">
          <Switch
            checked={item.isActive}
            onCheckedChange={(checked) => onToggleActive(item.id, checked)}
            aria-label="Toggle active status"
          />
        </div>
      </TableCell>
      <TableCell>
        <div className="flex items-center gap-2">
          <Button variant="ghost" size="sm" onClick={() => onEdit(item)} aria-label="Edit">
            <Edit className="h-4 w-4" />
          </Button>
          <Button variant="ghost" size="sm" onClick={() => onDelete(item)} aria-label="Delete">
            <Trash2 className="h-4 w-4" />
          </Button>
        </div>
      </TableCell>
    </TableRow>
  );
};

const LoadingRow: React.FC = () => (
  <TableRow>
    <TableCell>
      <Skeleton className="h-5 w-5" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-4 w-32" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-4 w-48" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-6 w-16" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-4 w-8" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-6 w-12" />
    </TableCell>
    <TableCell>
      <Skeleton className="h-8 w-24" />
    </TableCell>
  </TableRow>
);

export const MetadataConfigTable: React.FC<MetadataConfigTableProps> = ({
  data,
  onEdit,
  onDelete,
  onToggleActive,
  onReorder,
  isLoading = false,
  emptyMessage = 'No items found',
  showIcon = false,
}) => {
  const [items, setItems] = useState<MetadataConfigItem[]>(data);

  React.useEffect(() => {
    setItems(data);
  }, [data]);

  const sensors = useSensors(
    useSensor(PointerSensor),
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
    })
  );

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;

    if (over && active.id !== over.id) {
      const oldIndex = items.findIndex((item) => item.id === active.id);
      const newIndex = items.findIndex((item) => item.id === over.id);

      const newItems = arrayMove(items, oldIndex, newIndex);
      setItems(newItems);
      onReorder(newItems);
    }
  };

  if (isLoading) {
    return (
      <div className="rounded-md border">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead className="w-12"></TableHead>
              <TableHead>Name</TableHead>
              <TableHead>Display Name</TableHead>
              <TableHead>Status</TableHead>
              <TableHead className="text-center">Usage Count</TableHead>
              <TableHead>Active</TableHead>
              <TableHead>Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {[...Array(5)].map((_, i) => (
              <LoadingRow key={i} />
            ))}
          </TableBody>
        </Table>
      </div>
    );
  }

  if (items.length === 0) {
    return (
      <div className="rounded-md border p-12 text-center">
        <Package className="mx-auto h-12 w-12 text-muted-foreground mb-4" />
        <h3 className="text-lg font-semibold mb-2">No Items</h3>
        <p className="text-muted-foreground">{emptyMessage}</p>
      </div>
    );
  }

  return (
    <div className="rounded-md border">
      <DndContext sensors={sensors} collisionDetection={closestCenter} onDragEnd={handleDragEnd}>
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead className="w-12"></TableHead>
              <TableHead>Name</TableHead>
              <TableHead>Display Name</TableHead>
              <TableHead>Status</TableHead>
              <TableHead className="text-center">Usage Count</TableHead>
              <TableHead>Active</TableHead>
              <TableHead>Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            <SortableContext
              items={items.map((item) => item.id)}
              strategy={verticalListSortingStrategy}
            >
              {items.map((item) => (
                <SortableRow
                  key={item.id}
                  item={item}
                  onEdit={onEdit}
                  onDelete={onDelete}
                  onToggleActive={onToggleActive}
                  showIcon={showIcon}
                />
              ))}
            </SortableContext>
          </TableBody>
        </Table>
      </DndContext>
    </div>
  );
};
