import { useCallback, useMemo, useState } from 'react'
import { BookingContext } from './useBooking'

const noSelection = { slots: [], slotIndex: -1, tableId: '' }

const initialState = {
  date: '',
  guests: 2,
  name: '',
  phone: '',
  email: '',
  notes: '',
  ...noSelection,
}

export function BookingProvider({ children }) {
  const [state, setState] = useState(initialState)

  const set = useCallback((key, value) => {
    // Times and tables belong to one date and party size.
    const clears = key === 'date' || key === 'guests'
    setState((s) => ({ ...s, ...(clears && noSelection), [key]: value }))
  }, [])

  const loadSlots = useCallback((slots) => {
    setState((s) => {
      const stillFree = slots[s.slotIndex]?.freeTables?.some((t) => t.tableId === s.tableId)
      return stillFree ? { ...s, slots } : { ...s, ...noSelection, slots }
    })
  }, [])

  const reset = useCallback(() => setState(initialState), [])

  const toPayload = useCallback(() => {
    const slot = state.slots[state.slotIndex]
    const name = state.name.trim()
    if (!slot || !state.tableId || !name) return null

    return {
      startAt: slot.startAt,
      guestAmount: state.guests,
      tableId: state.tableId,
      snapshotName: name,
      snapshotPhone: state.phone.trim(),
      snapshotEmail: state.email.trim(),
      snapshotNotes: state.notes.trim(),
    }
  }, [state])

  const value = useMemo(
    () => ({ ...state, set, loadSlots, reset, toPayload }),
    [state, set, loadSlots, reset, toPayload],
  )

  return <BookingContext.Provider value={value}>{children}</BookingContext.Provider>
}
