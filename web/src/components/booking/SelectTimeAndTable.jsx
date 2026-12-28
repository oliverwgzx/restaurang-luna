import { useEffect, useState } from 'react'
import { useBooking } from '../../context/useBooking'
import { getDayAvailability, getTables, toUserMessage } from '../../api/bookingApi'
import { formatDate, formatGuests, formatTime } from '../../utils/format'
import Button from '../Button'
import Choice from './Choice'
import ErrorMessage from './ErrorMessage'
import FloorPlan from './FloorPlan'
import { actionsClass, eyebrowClass } from './styles'

export default function SelectTimeAndTable({ onBack, onNext }) {
  const { date, guests, slots, loadSlots, slotIndex, tableId, set } = useBooking()
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState('')
  const [attempt, setAttempt] = useState(0)
  const [allTables, setAllTables] = useState([])

  useEffect(() => {
    // Without the full list the plan still works; it just shows only the free tables.
    getTables()
      .then((tables) => setAllTables(tables ?? []))
      .catch((e) => console.error('Could not load tables for the floor plan', e))
  }, [])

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
            <p className="mt-2 text-sm text-ivory/70">Välj ett ledigt bord på kartan. Bordets storlek visar hur många det rymmer.</p>
            <div className="mt-4">
              <FloorPlan
                tables={allTables.length > 0 ? allTables : selectedSlot.freeTables}
                freeTableIds={new Set(selectedSlot.freeTables.map((t) => t.tableId))}
                guests={guests}
                selectedId={tableId}
                onSelect={(id) => set('tableId', id)}
              />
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
