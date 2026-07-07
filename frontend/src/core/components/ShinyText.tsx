import React from 'react'

interface ShinyTextProps {
  text: string
  disabled?: boolean
  speed?: number
  className?: string
  style?: React.CSSProperties
}

export default function ShinyText({
  text,
  disabled = false,
  speed = 4,
  className = '',
  style = {}
}: ShinyTextProps) {
  const animStyle: React.CSSProperties = disabled ? style : {
    ...style,
    animation: `shiny-text-animation ${speed}s infinite linear`,
    backgroundImage: 'linear-gradient(120deg, #94a3b8 30%, #ffffff 48%, #3b82f6 52%, #94a3b8 70%)',
    backgroundSize: '250% 100%',
    WebkitBackgroundClip: 'text',
    WebkitTextFillColor: 'transparent',
    backgroundClip: 'text',
    display: 'inline-block',
    fontWeight: 800,
    letterSpacing: '-0.03em',
  }

  return (
    <span className={`shiny-text ${className}`} style={animStyle}>{text}</span>
  )
}
