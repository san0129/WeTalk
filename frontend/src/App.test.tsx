import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import App from './App'

describe('App', () => {
  it('renders the application name and health link', () => {
    render(<App />)
    expect(screen.getByRole('heading', { name: 'WeTalk' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: '查看服务健康状态' })).toHaveAttribute('href', expect.stringContaining('/health/ready'))
  })
})
