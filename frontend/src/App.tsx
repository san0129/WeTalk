const apiUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:8080'

export default function App() {
  return (
    <main>
      <section className="card">
        <span className="eyebrow">REAL-TIME CONVERSATIONS</span>
        <h1>WeTalk</h1>
        <p>React、ASP.NET Core、MySQL 与 Redis 已准备就绪。</p>
        <a href={`${apiUrl}/health/ready`}>查看服务健康状态</a>
      </section>
    </main>
  )
}
