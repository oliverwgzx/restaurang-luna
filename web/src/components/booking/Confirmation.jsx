import { useBooking } from '../../context/useBooking'
import { formatDate, formatGuests, formatTime } from '../../utils/format'
import Button from '../Button'
import { eyebrowClass } from './styles'

export default function Confirmation({ bookingId, onReset }) {
  const { date, slots, slotIndex, guests, name, phone, email } = useBooking()
  const slot = slots[slotIndex]

  const rows = [
    ['Datum', formatDate(date)],
    ['Tid', slot && formatTime(slot.startAt)],
    ['Sällskap', formatGuests(guests)],
    ['Namn', name],
    ['Telefon', phone],
    ['E-post', email],
    ['Bokningsnummer', bookingId],
  ].filter(([, value]) => value)

  return (
    <>
      <p className="text-ivory/70">Ditt bord är bokat. Spara bokningsnumret om du behöver kontakta oss.</p>
      <dl className="mt-10 border-t border-ivory/15">
        {rows.map(([label, value]) => (
          <div key={label} className="flex flex-col gap-1 border-b border-ivory/15 py-4 sm:flex-row sm:justify-between">
            <dt className={eyebrowClass}>{label}</dt>
            <dd className="break-words">{value}</dd>
          </div>
        ))}
      </dl>
      <Button type="button" className="mt-12" onClick={onReset}>Gör en ny bokning</Button>
    </>
  )
}
