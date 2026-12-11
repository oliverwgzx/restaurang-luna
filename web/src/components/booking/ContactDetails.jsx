import { useState } from 'react'
import { useBooking } from '../../context/useBooking'
import { createBooking, toUserMessage } from '../../api/bookingApi'
import Button from '../Button'
import ErrorMessage from './ErrorMessage'
import Field from './Field'
import { actionsClass, fieldClass } from './styles'

export default function ContactDetails({ onBack, onConfirm }) {
  const { name, phone, email, notes, set, toPayload } = useBooking()
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(e) {
    e.preventDefault()
    const payload = toPayload()
    if (!payload) {
      setError('Fyll i ditt namn och kontrollera att du har valt tid och bord.')
      return
    }

    setBusy(true)
    setError('')
    try {
      const booking = await createBooking(payload)
      onConfirm(booking.bookingId)
    } catch (err) {
      setError(toUserMessage(err))
      setBusy(false)
    }
  }

  const field = (key) => ({
    id: `booking-${key}`,
    className: fieldClass,
    value: { name, phone, email, notes }[key],
    onChange: (e) => set(key, e.target.value),
  })

  return (
    <form onSubmit={handleSubmit}>
      <div className="grid gap-10 md:grid-cols-2">
        <div className="md:col-span-2">
          <Field label="Namn" htmlFor="booking-name">
            <input {...field('name')} type="text" autoComplete="name" required />
          </Field>
        </div>
        <Field label="Telefon (valfritt)" htmlFor="booking-phone">
          <input {...field('phone')} type="tel" autoComplete="tel" />
        </Field>
        <Field label="E-post (valfritt)" htmlFor="booking-email">
          <input {...field('email')} type="email" autoComplete="email" />
        </Field>
        <div className="md:col-span-2">
          <Field label="Önskemål (valfritt)" htmlFor="booking-notes">
            <textarea {...field('notes')} rows="3" placeholder="Allergier, barnstol eller något att fira?" />
          </Field>
        </div>
      </div>

      {error && (
        <div className="mt-10">
          <ErrorMessage>{error}</ErrorMessage>
        </div>
      )}

      <div className={actionsClass}>
        <Button type="button" variant="text" onClick={onBack} disabled={busy}>Tillbaka</Button>
        <Button type="submit" disabled={busy}>{busy ? 'Bokar…' : 'Bekräfta bokning'}</Button>
      </div>
    </form>
  )
}
