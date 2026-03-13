// This simple presentational component explains what the page is about.
// #TODO: Customize the wording if you want a different tone.
export function Heading() {
  return (
    <header style={{ textAlign: 'center', marginBlock: '2rem' }}>
      <h1>Bowling League – Marlins &amp; Sharks</h1>
      <p>
        This page lists bowlers from the Bowling League database, limited to the{' '}
        <strong>Marlins</strong> and <strong>Sharks</strong> teams.
      </p>
    </header>
  )
}

