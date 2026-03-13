// This component is responsible for rendering the table of bowlers.
// It is intentionally "dumb": it just takes data and displays it.
// The data-fetching logic lives in the App component.

export type Bowler = {
  fullName: string
  teamName: string
  address: string
  city: string
  state: string
  zip: string
  phoneNumber: string
}

type BowlerTableProps = {
  bowlers: Bowler[]
  loading: boolean
  error?: string
}

export function BowlerTable({ bowlers, loading, error }: BowlerTableProps) {
  if (loading) {
    return <p>Loading bowlers...</p>
  }

  if (error) {
    return <p style={{ color: 'red' }}>{error}</p>
  }

  if (bowlers.length === 0) {
    // #TODO: Later you could add a friendly "no data" illustration here.
    return <p>No bowlers found for Marlins or Sharks.</p>
  }

  return (
    <div style={{ overflowX: 'auto' }}>
      <table>
        <thead>
          <tr>
            <th>Bowler</th>
            <th>Team</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone</th>
          </tr>
        </thead>
        <tbody>
          {bowlers.map((b) => (
            <tr key={`${b.teamName}-${b.fullName}-${b.phoneNumber}`}>
              <td>{b.fullName}</td>
              <td>{b.teamName}</td>
              <td>{b.address}</td>
              <td>{b.city}</td>
              <td>{b.state}</td>
              <td>{b.zip}</td>
              <td>{b.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

