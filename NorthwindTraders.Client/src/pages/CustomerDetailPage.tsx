import { useEffect, useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { ApiError } from "../api/http";
import { nextSort, SortableTh, TableToolbar, type SortDir } from "../components/TableControls";
import { useCustomerDetailQuery, useCustomerOrdersQuery } from "../hooks/useNorthwindQueries";

function formatMoney(value: number) {
  return new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "USD",
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(value);
}

function formatDate(iso: string | null) {
  if (!iso) return "—";
  const d = new Date(iso);
  return Number.isNaN(d.getTime()) ? iso : d.toLocaleString();
}

function firstOrderSortDir(key: string): SortDir {
  return key === "orderDate" ? "desc" : "asc";
}

export function CustomerDetailPage() {
  const { customerId } = useParams<{ customerId: string }>();
  const [orderPage, setOrderPage] = useState(1);
  const [orderPageSize, setOrderPageSize] = useState(10);
  const [orderSortBy, setOrderSortBy] = useState("orderDate");
  const [orderSortDir, setOrderSortDir] = useState<SortDir>("desc");
  const { data, error, isLoading } = useCustomerDetailQuery(customerId);

  useEffect(() => {
    setOrderPage(1);
    setOrderSortBy("orderDate");
    setOrderSortDir("desc");
  }, [customerId]);

  const ordersQuery = useMemo(
    () => ({
      page: orderPage,
      pageSize: orderPageSize,
      sortBy: orderSortBy,
      sortDir: orderSortDir,
    }),
    [orderPage, orderPageSize, orderSortBy, orderSortDir],
  );
  const {
    data: ordersPaged,
    error: ordersError,
    isLoading: ordersLoading,
    isFetching: ordersFetching,
  } = useCustomerOrdersQuery(customerId, ordersQuery, Boolean(data));

  useEffect(() => {
    if (!ordersPaged) {
      return;
    }
    const maxPage = Math.max(1, Math.ceil(ordersPaged.totalCount / orderPageSize));
    if (orderPage > maxPage) {
      setOrderPage(maxPage);
    }
  }, [orderPage, orderPageSize, ordersPaged]);

  const detailError =
    !customerId
      ? "Missing customer id."
      : error instanceof ApiError && error.status === 404
        ? "Customer not found."
        : error instanceof Error
          ? error.message
          : null;

  function handleOrderSort(key: string) {
    const next = nextSort(key, { sortBy: orderSortBy, sortDir: orderSortDir }, firstOrderSortDir(key));
    setOrderSortBy(next.sortBy);
    setOrderSortDir(next.sortDir);
    setOrderPage(1);
  }

  return (
    <main className="page">
      <p className="back-row">
        <Link to="/customers">← Customers</Link>
      </p>

      {isLoading && <p className="muted">Loading…</p>}
      {detailError && (
        <p className="error" role="alert">
          {detailError}
        </p>
      )}

      {!isLoading && !detailError && data && (
        <>
          <h1>{data.companyName}</h1>
          <p className="lead mono">{data.customerId}</p>

          <section className="card" aria-label="Customer details">
            <h2 className="card-title">Profile</h2>
            <dl className="detail-grid card-body">
              <dt>Contact</dt>
              <dd>{data.contactName ?? "—"}</dd>
              <dt>Title</dt>
              <dd>{data.contactTitle ?? "—"}</dd>
              <dt>Address</dt>
              <dd>
                {[data.address, data.city, data.region, data.postalCode, data.country]
                  .filter(Boolean)
                  .join(", ") || "—"}
              </dd>
              <dt>Phone</dt>
              <dd>{data.phone ?? "—"}</dd>
              <dt>Fax</dt>
              <dd>{data.fax ?? "—"}</dd>
            </dl>
          </section>

          <section className="card table-section" aria-label="Order history">
            <h2 className="card-title">Order history</h2>
            {(ordersLoading || ordersFetching) && <p className="card-body muted">Loading orders…</p>}
            {ordersError && (
              <p className="error card-body" role="alert">
                {ordersError instanceof Error ? ordersError.message : "Request failed"}
              </p>
            )}
            {!ordersLoading && !ordersError && ordersPaged && ordersPaged.totalCount === 0 && (
              <p className="card-body muted">No orders on file.</p>
            )}
            {!ordersLoading && !ordersError && ordersPaged && ordersPaged.items.length > 0 && (
              <>
                <TableToolbar
                  page={orderPage}
                  pageSize={orderPageSize}
                  totalCount={ordersPaged.totalCount}
                  onPageChange={setOrderPage}
                  onPageSizeChange={(n) => {
                    setOrderPageSize(n);
                    setOrderPage(1);
                  }}
                />
                <div className="product-table-wrap card-body">
                  <table className="product-table">
                    <thead>
                      <tr>
                        <SortableTh
                          label="Order"
                          sortKey="orderId"
                          sortBy={orderSortBy}
                          sortDir={orderSortDir}
                          onSort={handleOrderSort}
                          align="end"
                        />
                        <SortableTh
                          label="Date"
                          sortKey="orderDate"
                          sortBy={orderSortBy}
                          sortDir={orderSortDir}
                          onSort={handleOrderSort}
                        />
                        <SortableTh
                          label="Lines"
                          sortKey="productLineCount"
                          sortBy={orderSortBy}
                          sortDir={orderSortDir}
                          onSort={handleOrderSort}
                          align="end"
                        />
                        <SortableTh
                          label="Total"
                          sortKey="totalValue"
                          sortBy={orderSortBy}
                          sortDir={orderSortDir}
                          onSort={handleOrderSort}
                          align="end"
                        />
                      </tr>
                    </thead>
                    <tbody>
                      {ordersPaged.items.map((o) => (
                        <tr key={o.orderId}>
                          <td className="num">{o.orderId}</td>
                          <td>{formatDate(o.orderDate)}</td>
                          <td className="num">{o.productLineCount}</td>
                          <td className="num">{formatMoney(o.totalValue)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
                <TableToolbar
                  className="table-toolbar--footer"
                  page={orderPage}
                  pageSize={orderPageSize}
                  totalCount={ordersPaged.totalCount}
                  onPageChange={setOrderPage}
                  onPageSizeChange={(n) => {
                    setOrderPageSize(n);
                    setOrderPage(1);
                  }}
                />
              </>
            )}
          </section>
        </>
      )}
    </main>
  );
}
