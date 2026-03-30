import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { nextSort, SortableTh, TableToolbar, type SortDir } from "../components/TableControls";
import { useCustomersQuery } from "../hooks/useNorthwindQueries";

const defaultSortDir: SortDir = "asc";

export function CustomersPage() {
  const [draftFilter, setDraftFilter] = useState("");
  const [appliedFilter, setAppliedFilter] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(25);
  const [sortBy, setSortBy] = useState("companyName");
  const [sortDir, setSortDir] = useState<SortDir>(defaultSortDir);
  const query = useMemo(
    () => ({
      page,
      pageSize,
      sortBy,
      sortDir,
      name: appliedFilter || undefined,
    }),
    [appliedFilter, page, pageSize, sortBy, sortDir],
  );
  const { data: paged, error, isLoading, isFetching } = useCustomersQuery(query);

  useEffect(() => {
    if (!paged) {
      return;
    }
    const maxPage = Math.max(1, Math.ceil(paged.totalCount / pageSize));
    if (page > maxPage) {
      setPage(maxPage);
    }
  }, [page, pageSize, paged]);

  function handleSort(key: string) {
    const next = nextSort(key, { sortBy, sortDir }, defaultSortDir);
    setSortBy(next.sortBy);
    setSortDir(next.sortDir);
    setPage(1);
  }

  return (
    <main className="page">
      <h1>Customers</h1>
      <p className="lead">
        Search by company or contact name. Select a customer to view profile and order history. Sorting and paging are
        handled by the API.
      </p>

      <form
        className="filter-row card"
        onSubmit={(ev) => {
          ev.preventDefault();
          setAppliedFilter(draftFilter.trim());
          setPage(1);
        }}
      >
        <label className="filter-label" htmlFor="customer-name-filter">
          Filter by name
        </label>
        <div className="filter-controls">
          <input
            id="customer-name-filter"
            type="search"
            className="filter-input"
            value={draftFilter}
            onChange={(e) => setDraftFilter(e.target.value)}
            placeholder="Company or contact…"
            autoComplete="off"
          />
          <button type="submit" className="btn">
            Search
          </button>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => {
              setDraftFilter("");
              setAppliedFilter("");
              setPage(1);
            }}
          >
            Clear
          </button>
        </div>
      </form>

      <section className="card table-section" aria-label="Customer list">
        <h2 className="card-title">Directory</h2>
        {(isLoading || isFetching) && <p className="card-body muted">Loading…</p>}
        {error && (
          <p className="error card-body" role="alert">
            {error instanceof Error ? error.message : "Request failed"}
          </p>
        )}
        {!isLoading && !error && paged && paged.items.length === 0 && (
          <p className="card-body muted">No customers match this filter.</p>
        )}
        {!isLoading && !error && paged && paged.items.length > 0 && (
          <>
            <TableToolbar
              page={page}
              pageSize={pageSize}
              totalCount={paged.totalCount}
              onPageChange={setPage}
              onPageSizeChange={(n) => {
                setPageSize(n);
                setPage(1);
              }}
            />
            <div className="product-table-wrap card-body">
              <table className="product-table">
                <thead>
                  <tr>
                    <SortableTh
                      label="ID"
                      sortKey="customerId"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                    />
                    <SortableTh
                      label="Company"
                      sortKey="companyName"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                    />
                    <SortableTh
                      label="Contact"
                      sortKey="contactName"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                    />
                    <SortableTh
                      label="Orders"
                      sortKey="orderCount"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                      align="end"
                    />
                  </tr>
                </thead>
                <tbody>
                  {paged.items.map((c) => (
                    <tr key={c.customerId}>
                      <td className="mono">
                        <Link to={`/customers/${encodeURIComponent(c.customerId)}`}>{c.customerId}</Link>
                      </td>
                      <td>{c.companyName}</td>
                      <td>{c.contactName ?? "—"}</td>
                      <td className="num">{c.orderCount}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <TableToolbar
              className="table-toolbar--footer"
              page={page}
              pageSize={pageSize}
              totalCount={paged.totalCount}
              onPageChange={setPage}
              onPageSizeChange={(n) => {
                setPageSize(n);
                setPage(1);
              }}
            />
          </>
        )}
      </section>
    </main>
  );
}
