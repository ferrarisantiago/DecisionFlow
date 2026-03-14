import { useApiResource } from '../hooks/useApiResource'
import type { ReportSummary } from '../types/api'

function ReportsPage() {
  const { data, isLoading, error } = useApiResource<ReportSummary[]>('/reports/summary', [])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Reports</span>
          <h3>Management summary</h3>
        </div>
        <p>This page is restricted to Admin and Manager roles.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="stats-grid">
        {isLoading ? (
          <article className="stat-card stat-card--blue">
            <span>Loading</span>
            <strong>...</strong>
          </article>
        ) : (
          data.map((report) => (
            <article key={report.label} className="stat-card stat-card--blue">
              <span>{report.label}</span>
              <strong>{report.value}</strong>
            </article>
          ))
        )}
      </div>
    </section>
  )
}

export default ReportsPage
