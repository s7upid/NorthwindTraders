import { keepPreviousData, useQuery } from "@tanstack/react-query";
import {
  fetchCustomerDetail,
  fetchCustomerOrders,
  fetchCustomers,
  fetchProducts,
  type ListQuery,
  type NamedListQuery,
} from "../api/queries";

export function useCustomersQuery(query: NamedListQuery) {
  return useQuery({
    queryKey: ["customers", query],
    queryFn: () => fetchCustomers(query),
    placeholderData: keepPreviousData,
  });
}

export function useCustomerDetailQuery(customerId: string | undefined) {
  return useQuery({
    queryKey: ["customer", customerId],
    queryFn: () => fetchCustomerDetail(customerId ?? ""),
    enabled: Boolean(customerId),
  });
}

export function useCustomerOrdersQuery(
  customerId: string | undefined,
  query: ListQuery,
  enabled: boolean,
) {
  return useQuery({
    queryKey: ["customer-orders", customerId, query],
    queryFn: () => fetchCustomerOrders(customerId ?? "", query),
    enabled: Boolean(customerId) && enabled,
    placeholderData: keepPreviousData,
  });
}

export function useProductsQuery(query: NamedListQuery) {
  return useQuery({
    queryKey: ["products", query],
    queryFn: () => fetchProducts(query),
    placeholderData: keepPreviousData,
  });
}
