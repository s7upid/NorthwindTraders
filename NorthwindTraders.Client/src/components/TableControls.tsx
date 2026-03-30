import type { ReactNode } from "react";

export type SortDir = "asc" | "desc";

type TableToolbarProps = {
  page: number;
  pageSize: number;
  totalCount: number;
  onPageChange: (page: number) => void;
  onPageSizeChange: (size: number) => void;
  pageSizeOptions?: number[];
  /** Extra classes, e.g. `table-toolbar--footer` for the bar below the table. */
  className?: string;
};

export function TableToolbar({
  page,
  pageSize,
  totalCount,
  onPageChange,
  onPageSizeChange,
  pageSizeOptions = [10, 25, 50, 100],
  className,
}: TableToolbarProps) {
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
  const safePage = Math.min(Math.max(1, page), totalPages);
  const from = totalCount === 0 ? 0 : (safePage - 1) * pageSize + 1;
  const to = Math.min(safePage * pageSize, totalCount);

  return (
    <div className={["table-toolbar", className].filter(Boolean).join(" ")}>
      <div className="table-toolbar-meta muted">
        {totalCount === 0 ? "No rows" : `Showing ${from}–${to} of ${totalCount}`}
      </div>
      <div className="table-toolbar-controls">
        <label className="table-toolbar-label">
          Rows per page{" "}
          <select
            className="table-toolbar-select"
            value={pageSize}
            onChange={(e) => onPageSizeChange(Number(e.target.value))}
          >
            {pageSizeOptions.map((n) => (
              <option key={n} value={n}>
                {n}
              </option>
            ))}
          </select>
        </label>
        <button
          type="button"
          className="btn btn-secondary btn-sm"
          disabled={safePage <= 1}
          onClick={() => onPageChange(safePage - 1)}
        >
          Previous
        </button>
        <span className="table-toolbar-meta muted">
          Page {safePage} / {totalPages}
        </span>
        <button
          type="button"
          className="btn btn-secondary btn-sm"
          disabled={safePage >= totalPages}
          onClick={() => onPageChange(safePage + 1)}
        >
          Next
        </button>
      </div>
    </div>
  );
}

type SortableThProps = {
  label: ReactNode;
  sortKey: string;
  sortBy: string;
  sortDir: SortDir;
  onSort: (key: string) => void;
  align?: "start" | "end";
};

export function SortableTh({
  label,
  sortKey,
  sortBy,
  sortDir,
  onSort,
  align = "start",
}: SortableThProps) {
  const active = sortBy === sortKey;
  const indicator = !active ? "" : sortDir === "asc" ? " ↑" : " ↓";
  return (
    <th className={align === "end" ? "num" : undefined}>
      <button
        type="button"
        className="th-sort"
        aria-pressed={active}
        onClick={() => onSort(sortKey)}
      >
        {label}
        <span className="th-sort-indicator" aria-hidden>
          {indicator}
        </span>
      </button>
    </th>
  );
}

export function nextSort(
  key: string,
  prev: { sortBy: string; sortDir: SortDir },
  firstClickDir: SortDir,
): { sortBy: string; sortDir: SortDir } {
  if (prev.sortBy !== key) {
    return { sortBy: key, sortDir: firstClickDir };
  }
  return { sortBy: key, sortDir: prev.sortDir === "asc" ? "desc" : "asc" };
}
