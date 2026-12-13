import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Navigate, useLocation } from 'react-router'
import { z } from 'zod'
import { Logo } from '@/components/layout/Logo'
import { Button } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import { ErrorAlert, Field, Input } from '@/components/ui/field'
import { ThemeToggle } from '@/features/theme/ThemeToggle'
import { errorMessage } from '@/lib/errorMessages'
import { useLogin, useSession } from './useAuth'

const schema = z.object({
  email: z.string().min(1, 'Enter your e-mail.'),
  password: z.string().min(1, 'Enter your password.'),
})

export function LoginPage() {
  const { data: user } = useSession()
  const login = useLogin()
  const location = useLocation()
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({ resolver: zodResolver(schema), defaultValues: { email: '', password: '' } })

  if (user) return <Navigate to={location.state?.from ?? '/'} replace />

  return (
    <div className="relative flex h-full items-center justify-center overflow-y-auto bg-muted/40 p-4">
      <div className="absolute right-4 top-4">
        <ThemeToggle />
      </div>
      <Card className="w-full max-w-sm space-y-6 p-6">
        <div className="flex flex-col items-center gap-3 text-center">
          <Logo />
          <p className="text-sm text-muted-foreground">Sign in to manage your clients.</p>
        </div>
        <form className="space-y-4" noValidate onSubmit={handleSubmit((values) => login.mutate(values))}>
          {login.error && <ErrorAlert message={errorMessage(login.error)} />}
          <Field id="email" label="E-mail" error={errors.email?.message}>
            <Input id="email" type="email" autoComplete="username" autoFocus aria-invalid={!!errors.email} {...register('email')} />
          </Field>
          <Field id="password" label="Password" error={errors.password?.message}>
            <Input id="password" type="password" autoComplete="current-password" aria-invalid={!!errors.password} {...register('password')} />
          </Field>
          <Button type="submit" className="w-full" loading={login.isPending}>
            Sign in
          </Button>
        </form>
      </Card>
    </div>
  )
}
