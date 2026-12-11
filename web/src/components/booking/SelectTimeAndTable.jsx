import { useEffect, useState } from 'react'
import { useBooking } from '../../context/useBooking'
import { getDayAvailability, toUserMessage } from '../../api/bookingApi'
import { formatDate, formatGuests, formatTime } from '../../utils/format'
import Button from '../Button'
import Choice from './Choice'
import ErrorMessage from './ErrorMessage'
import { actionsClass, eyebrowClass } from './styles'

export default function SelectTimeAndTable({ onBack, onNext }) {
  const { date, guests, slots, loadSlots, slotIndex, tableId, set } = useBooking()
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState('')
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    // A slow, outdated response must not overwrite a newer one.
    let stale = false
    setStatus('loading')
    getDayAvailability({ date, guests })
      .then((day) => {
        if (stale) return
        loadSlots(day?.slots ?? [])
        setStatus('ready')
      })
      .catch((e) => {
        if (stale) return
        setError(toUserMessage(e))
        setStatus('error')
      })
    return () => {
      stale = true
    }
  }, [date, guests, loadSlots, attempt])

  const selectedSlot = slots[slotIndex]
  const fullyBooked = slots.every((slot) => !slot.freeTables?.length)

  return (
    <form
      onSubmit={(e) => {
        e.preventDefault()
        onNext()
      }}
    >
      <p className="text-ivory/70">
        {formatDate(date)}, {formatGuests(guests)}
      </p>

      <div className="mt-10 space-y-10">
        {status === 'loading' && <p role="status" className="text-ivory/70">Hämtar lediga tider…</p>}

        {status === 'error' && (
          <ErrorMessage>
            <p>{error}</p>
            <Button type="button" variant="text" onClick={() => setAttempt((n) => n + 1)}>Försök igen</Button>
          </ErrorMessage>
        )}

        {status === 'ready' && fullyBooked && (
          <p role="status">Vi är tyvärr fullbokade den här dagen. Gå tillbaka och välj ett annat datum.</p>
        )}

        {status === 'ready' && !fullyBooked && (
          <fieldset>
            <legend className={eyebrowClass}>Tid</legend>
            <div className="mt-4 grid grid-cols-2 gap-3 sm:grid-cols-4">
              {slots.map((slot, i) => (
                <Choice
                  key={slot.startAt}
                  name="slot"
                  checked={slotIndex === i}
                  disabled={!slot.freeTables?.length}
                  onChange={() => {
                    set('slotIndex', i)
                    set('tableId', '')
                  }}
                >
                  <span className="font-display text-2xl lining-nums">{formatTime(slot.startAt)}</span>
                </Choice>
              ))}
            </div>
          </fieldset>
        )}

        {status === 'ready' && selectedSlot && (
          <fieldset>
            <legend className={eyebrowClass}>Bord</legend>
            <div className="mt-4 grid grid-cols-2 gap-3 sm:grid-cols-4">
              {selectedSlot.freeTables.map((table) => (
                <Choice
                  key={table.tableId}
                  name="table"
                  checked={tableId === table.tableId}
                  onChange={() => set('tableId', table.tableId)}
                >
                  <span className="block font-display text-2xl lining-nums">{table.tableNr ?? `Bord ${table.tableId}`}</span>
                  <span className="text-sm">{table.capacity} platser</span>
                </Choice>
              ))}
            </div>
          </fieldset>
        )}
      </div>

      <div className={actionsClass}>
        <Button type="button" variant="text" onClick={onBack}>Tillbaka</Button>
        <Button type="submit" disabled={status !== 'ready' || !selectedSlot || !tableId}>Fortsätt</Button>
      </div>
    </form>
  )
}
