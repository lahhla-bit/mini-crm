import { Monitor, Moon, Sun } from 'lucide-react'
import { cn } from '@/lib/utils'
import { themes, useTheme } from './theme'

const options = {
  light: { label: 'Light', icon: Sun },
  dark: { label: 'Dark', icon: Moon },
  system: { label: 'System', icon: Monitor },
}

export function ThemeToggle() {
  const { theme, setTheme } = useTheme()

  return (
    <div role="group" aria-label="Theme" className="flex gap-1 rounded-full border bg-card p-1">
      {themes.map((option) => {
        const { label, icon: Icon } = options[option]

        return (
          <button
            key={option}
            type="button"
            aria-label={label}
            title={label}
            aria-pressed={theme === option}
            onClick={() => setTheme(option)}
            className={cn(
              'flex h-7 w-7 items-center justify-center rounded-full transition-colors',
              theme === option ? 'bg-primary text-primary-foreground' : 'text-muted-foreground hover:bg-accent',
            )}
          >
            <Icon className="h-4 w-4" />
          </button>
        )
      })}
    </div>
  )
}
