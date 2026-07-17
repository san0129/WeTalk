import { useEffect, useState } from 'react'
import { HubConnectionBuilder } from '@microsoft/signalr'

const apiUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:8080'

type ConnectionState = 'connecting' | 'connected' | 'offline'

export default function App() {
  const [state, setState] = useState<ConnectionState>('connecting')

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl(`${apiUrl}/hubs/chat`)
      .withAutomaticReconnect()
      .build()

    connection.start()
      .then(() => setState('connected'))
      .catch(() => setState('offline'))

    return () => { void connection.stop() }
  }, [])

  return (
    <main>
      <section className="hero">
        <span className={`status ${state}`} aria-label="connection status">{state}</span>
        <p className="eyebrow">REALTIME CONVERSATIONS</p>
        <h1>WeTalk</h1>
        <p className="subtitle">A focused space for your team to connect.</p>
      </section>
    </main>
  )
}
