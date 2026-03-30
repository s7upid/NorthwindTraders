import { useEffect, useMemo, useState } from "react";
import { nextSort, SortableTh, TableToolbar, type SortDir } from "../components/TableControls";
import { useProductsQuery } from "../hooks/useNorthwindQueries";

const defaultSortDir: SortDir = "asc";

export function ProductsPage() {
  const [draftName, setDraftName] = useState("");
  const [appliedName, setAppliedName] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(25);
  const [sortBy, setSortBy] = useState("productName");
  const [sortDir, setSortDir] = useState<SortDir>(defaultSortDir);
  const query = useMemo(
    () => ({
      page,
      pageSize,
      sortBy,
      sortDir,
      name: appliedName || undefined,
    }),
    [appliedName, page, pageSize, sortBy, sortDir],
  );
  const { data: paged, error, isLoading, isFetching } = useProductsQuery(query);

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
      <h1>Products</h1>
      <p className="lead">Active catalog with server-side sorting and paging.</p>

      <form
        className="filter-row card"
        onSubmit={(ev) => {
          ev.preventDefault();
          setAppliedName(draftName.trim());
          setPage(1);
        }}
      >
        <label className="filter-label" htmlFor="product-name-filter">
          Filter by name
        </label>
        <div className="filter-controls">
          <input
            id="product-name-filter"
            type="search"
            className="filter-input"
            value={draftName}
            onChange={(e) => setDraftName(e.target.value)}
            placeholder="Product name…"
            autoComplete="off"
          />
          <button type="submit" className="btn">
            Search
          </button>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => {
              setDraftName("");
              setAppliedName("");
              setPage(1);
            }}
          >
            Clear
          </button>
        </div>
      </form>

      <section className="card table-section" aria-label="Product list">
        <h2 className="card-title">Catalog</h2>
        {(isLoading || isFetching) && <p className="card-body muted">Loading…</p>}
        {error && (
          <p className="error card-body" role="alert">
            {error instanceof Error ? error.message : "Request failed"}
          </p>
        )}
        {!isLoading && !error && paged && paged.items.length === 0 && (
          <p className="card-body muted">No products match this filter.</p>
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
                      sortKey="productId"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                      align="end"
                    />
                    <SortableTh
                      label="Product"
                      sortKey="productName"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                    />
                    <SortableTh
                      label="Category"
                      sortKey="categoryId"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                      align="end"
                    />
                    <SortableTh
                      label="Unit price"
                      sortKey="unitPrice"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                      align="end"
                    />
                    <SortableTh
                      label="In stock"
                      sortKey="unitsInStock"
                      sortBy={sortBy}
                      sortDir={sortDir}
                      onSort={handleSort}
                      align="end"
                    />
                  </tr>
                </thead>
                <tbody>
                  {paged.items.map((p) => (
                    <tr key={p.productId}>
                      <td className="num">{p.productId}</td>
                      <td>{p.productName}</td>
                      <td className="num">{p.categoryId ?? "—"}</td>
                      <td className="num">
                        {p.unitPrice != null ? p.unitPrice.toFixed(2) : "—"}
                      </td>
                      <td className="num">{p.unitsInStock}</td>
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
