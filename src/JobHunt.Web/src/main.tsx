import { StrictMode, useEffect, useState } from 'react'
import { createRoot } from 'react-dom/client'
import './styles.css'

type FoundationStatus = {
  mode: string
  databaseConfigured: boolean
  discoveryEnabled: boolean
  aiEnabled: boolean
  personalDataEnabled: boolean
}

function App() {
  const [status, setStatus] = useState<FoundationStatus | null>(null)
  const [error, setError] = useState(false)
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    setStatus(null)
    setError(false)
    const timeout = window.setTimeout(() => controller.abort(), 8000)
    let active = true
    fetch('/api/system', { signal: controller.signal, cache: 'no-store' })
      .then(async response => {
        if (!response.ok) throw new Error('API unavailable')
        const result: unknown = await response.json()
        if (!result || typeof result !== 'object' ||
          !('mode' in result) || result.mode !== 'synthetic-development' ||
          !('databaseConfigured' in result) || typeof result.databaseConfigured !== 'boolean' ||
          !('discoveryEnabled' in result) || result.discoveryEnabled !== false ||
          !('aiEnabled' in result) || result.aiEnabled !== false ||
          !('personalDataEnabled' in result) || result.personalDataEnabled !== false) {
          throw new Error('Unexpected API response')
        }
        if (active) setStatus(result as FoundationStatus)
      })
      .catch(() => { if (active) setError(true) })
      .finally(() => window.clearTimeout(timeout))
    return () => { active = false; controller.abort(); window.clearTimeout(timeout) }
  }, [attempt])

  return (
    <main>
      <header><span className="wordmark">Job Hunt</span><span className="badge">Development foundation</span></header>
      <section className="intro">
        <p className="eyebrow">A more focused job search</p>
        <h1>Spend your time on<br />the right opportunities.</h1>
        <p className="lede">Find relevant jobs, understand the fit, and prepare your application from experience you can stand behind.</p>
      </section>
      <section className="panel" aria-labelledby="status-title">
        <h2 id="status-title">Foundation status</h2>
        <div role="status" aria-live="polite">
          {error ? <p>The API is unavailable. Start the API using the setup guide, then <button onClick={() => setAttempt(value => value + 1)}>try again</button>.</p> :
            !status ? <p>Checking the API…</p> :
              <ul>
                <li><span>API</span><strong>Connected</strong></li>
                <li><span>SQL Server</span><strong>{status.databaseConfigured ? 'Configured · connection not checked' : 'Optional · not configured'}</strong></li>
                <li><span>Discovery and AI</span><strong>Not enabled</strong></li>
              </ul>}
        </div>
        <p className="notice">Synthetic development only. Profile import, matching, application materials, and tracking are planned. Do not enter real personal data yet.</p>
      </section>
      <footer>First milestone: a secure foundation for your profile and application workflow.</footer>
    </main>
  )
}

createRoot(document.getElementById('root')!).render(<StrictMode><App /></StrictMode>)
