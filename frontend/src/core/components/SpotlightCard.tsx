import React, { useRef, useState } from 'react'

interface SpotlightCardProps {
  children: React.ReactNode
  className?: string
  style?: React.CSSProperties
  spotlightColor?: string
}

export default function SpotlightCard({
  children,
  className = '',
  style = {},
  spotlightColor = 'rgba(59, 130, 246, 0.08)'
}: SpotlightCardProps) {
  const cardRef = useRef<HTMLDivElement>(null)
  const [coords, setCoords] = useState({ x: 0, y: 0 })
  const [isFocused, setIsFocused] = useState(false)

  const handleMouseMove = (e: React.MouseEvent<HTMLDivElement>) => {
    if (!cardRef.current) return
    const rect = cardRef.current.getBoundingClientRect()
    setCoords({ x: e.clientX - rect.left, y: e.clientY - rect.top })
  }

  const isFlex = style.display === 'flex'
  const innerStyle: React.CSSProperties = {
    position: 'relative',
    zIndex: 1,
    height: '100%',
    width: '100%',
    display: isFlex ? 'flex' : undefined,
    flexDirection: isFlex ? (style.flexDirection || 'column') : undefined,
    flex: isFlex ? 1 : undefined
  }

  return (
    <div
      ref={cardRef}
      onMouseMove={handleMouseMove}
      onMouseEnter={() => setIsFocused(true)}
      onMouseLeave={() => setIsFocused(false)}
      className={`spotlight-card ${className}`}
      style={{ ...style, position: 'relative', overflow: 'hidden' }}
    >
      {isFocused && (
        <div style={{
          position: 'absolute', top: 0, left: 0, right: 0, bottom: 0,
          pointerEvents: 'none',
          background: `radial-gradient(350px circle at ${coords.x}px ${coords.y}px, ${spotlightColor}, transparent 80%)`,
          zIndex: 0
        }} />
      )}
      <div style={innerStyle}>{children}</div>
    </div>
  )
}
