import { render, screen } from '@testing-library/react'
import { expect, test, vi } from 'vitest'
import App from './App'

vi.mock('@microsoft/signalr', () => ({
  HubConnectionBuilder: class {
    withUrl() { return this }
    withAutomaticReconnect() { return this }
    build() { return { start: () => Promise.resolve(), stop: () => Promise.resolve() } }
  },
}))

test('renders the product name', () => {
  render(<App />)
  expect(screen.getByRole('heading', { name: 'WeTalk' })).toBeInTheDocument()
})
