export interface SalesStatistic {
  period: string;
  totalSales: number;
  orderCount: number;
}

export interface OrderStatusStatistic {
  status: string;
  count: number;
}

export interface LowStockDashboardItem {
  productId: number;
  productName: string;
  availableStock: number;
  reorderLevel: number;
}

export interface ProductSalesStatistic {
  productId: number;
  productName: string;
  quantitySold: number;
  revenue: number;
}

export interface DashboardSummary {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
  salesStatistics: SalesStatistic[];
  orderStatusSummary: OrderStatusStatistic[];
  lowStockProducts: LowStockDashboardItem[];
  productSales: ProductSalesStatistic[];
}
