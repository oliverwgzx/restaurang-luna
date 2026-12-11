import { useBooking } from '../../context/useBooking'
import { todayInStockholm } from '../../utils/format'
import Button from '../Button'
import Field from './Field'
import { actionsClass, fieldClass } from './styles'

export default function SelectDate({ onNext }) {
  const { date, guests, set } = useBooking()

  return (
    <form
      onSubmit={(e) => {
        e.preventDefault()
        onNext()
      }}
    >
      <div className="grid gap-10 md:grid-cols-2">
        <Field label="Datum" htmlFor="booking-date">
          <input
            id="booking-date"
            type="date"
            className={fieldClass}
            value={date}
            min={todayInStockholm()}
            onChange={(e) => set('date', e.target.value)}
            required
          />
        </Field>
        <Field label="Antal gäster" htmlFor="booking-guests">
          <select
            id="booking-guests"
            className={fieldClass}
            value={guests}
            onChange={(e) => set('guests', Number(e.target.value))}
          >
            {[1, 2, 3, 4, 5, 6, 7, 8].map((n) => (
              <option key={n} value={n} className="bg-ink">
                {n} {n === 1 ? 'gäst' : 'gäster'}
              </option>
            ))}
          </select>
        </Field>
      </div>
      <div className={actionsClass}>
        <span />
        <Button type="submit">Visa lediga tider</Button>
      </div>
    </form>
  )
}
