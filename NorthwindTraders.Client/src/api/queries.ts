import { fetchJson } from "./http";
import type { CustomerDetail } from "../types/CustomerDetail";
import type { CustomerSummary } from "../types/CustomerSummary";
import type { OrderHistoryItem } from "../types/OrderHistoryItem";
import type { PagedResult } from "../types/PagedResult";
import type { ProductRow } from "../types/ProductRow";

export type ListQuery = {
  page: number;
  pageSize: number;
  sortBy: string;
  sortDir: "asc" | "desc";
};

export type NamedListQuery = ListQuery & {
  name?: string;
};

function withQuery(path: string, query: Record<string, string | undefined>) {
  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(query)) {
    if (value) {
      params.set(key, value);
    }
  }
  return `${path}?${params.toString()}`;
}

export function fetchCustomers(query: NamedListQuery) {
  return fetchJson<PagedResult<CustomerSummary>>(
    withQuery("/api/customers", {
      page: String(query.page),
      pageSize: String(query.pageSize),
      sortBy: query.sortBy,
      sortDir: query.sortDir,
      name: query.name,
    }),
  );
}

export function fetchCustomerDetail(customerId: string) {
  return fetchJson<CustomerDetail>(`/api/customers/${encodeURIComponent(customerId)}`);
}

export function fetchCustomerOrders(customerId: string, query: ListQuery) {
  return fetchJson<PagedResult<OrderHistoryItem>>(
    withQuery(`/api/customers/${encodeURIComponent(customerId)}/orders`, {
      page: String(query.page),
      pageSize: String(query.pageSize),
      sortBy: query.sortBy,
      sortDir: query.sortDir,
    }),
  );
}

export function fetchProducts(query: NamedListQuery) {
  return fetchJson<PagedResult<ProductRow>>(
    withQuery("/api/products", {
      page: String(query.page),
      pageSize: String(query.pageSize),
      sortBy: query.sortBy,
      sortDir: query.sortDir,
      name: query.name,
    }),
  );
}
