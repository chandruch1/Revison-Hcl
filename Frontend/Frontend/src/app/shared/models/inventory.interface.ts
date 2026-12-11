export interface InventoryItem {
  inventoryId: number;
  productId: number;
  productName: string;
  availableStock: number;
  reorderLevel: number;
  lastUpdated: string;
}

export interface UpdateInventoryRequest {
  availableStock: number;
  reorderLevel: number;
}

export interface AdjustInventoryRequest {
  adjustment: number;
}
