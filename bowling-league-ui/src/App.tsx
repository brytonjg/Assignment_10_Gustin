import { useEffect, useState } from 'react'
import './App.css'
import { Heading } from './components/Heading'
import { BowlerTable, type Bowler } from './components/BowlerTable'

// This is the "smart" component that:
// - Fetches data from the ASP.NET API
// - Manages loading/error state
// - Passes the data down into presentational components
function App() {
  const [bowlers, setBowlers] = useState<Bowler[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | undefined>()

  useEffect(() => {
    // #TODO: If you change the API base URL/port, update this fetch call.
    // For development we assume the ASP.NET API is running on https://localhost:5001 or http://localhost:5000.
    const fetchBowlers = async () => {
      try {
        setLoading(true)
        setError(undefined)

        const response = await fetch('http://localhost:5203/api/bowlers')

        if (!response.ok) {
          throw new Error(`API request failed with status ${response.status}`)
        }

        const data = (await response.json()) as Bowler[]
        setBowlers(data)
      } catch (err) {
        console.error(err)
        setError('Unable to load bowlers from the API.')
      } finally {
        setLoading(false)
      }
    }

    fetchBowlers()
  }, [])

  return (
    <main style={{ maxWidth: '1200px', margin: '0 auto', padding: '1rem' }}>
      <Heading />
      <BowlerTable bowlers={bowlers} loading={loading} error={error} />
    </main>
  )
}

export default App
