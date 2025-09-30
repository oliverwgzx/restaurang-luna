import { createContext, useContext, useMemo, useState, useCallback } from "react";


const BookingContext = createContext(null);

export function BookingProvider({ children }) {
  const [state, setState] = useState({
    date: '',
    guests: 1,
    slots: [],         // from availability
    slotIndex: -1,     // which slot is picked
    tableId: '',       // user-picked table id (string or number)
    name: '',
    phone: '',
    email: '',
    notes: '',
  });

  const set = useCallback((key, val) => {
    setState(s => ({ ...s, [key]: val }));
  }, []);

  const setSlots = useCallback((list) => {
    setState(s => ({ ...s, slots: list }));
  }, []);

  const toPayload = useCallback(() => {
    const { slots, slotIndex, tableId, guests, name, phone, email, notes } = state;
    const slot = slots?.[slotIndex];
    if (!slot || !tableId || !guests || !name) return null;

    // ensure numeric tableId
    const numericTableId = typeof tableId === 'string' ? parseInt(tableId, 10) : tableId;

    return {
      startAt: (slot.startAt), 
      guestAmount: guests,
      tableId: numericTableId,
      snapshotName: name,
      snapshotPhone: phone || '',
      snapshotEmail: email || '',
      snapshotNotes: notes || '',
    };
  }, [state]);

  const value = useMemo(() => ({
    ...state,
    set,
    setSlots,
    toPayload,
  }), [state, set, setSlots, toPayload]);

  return <BookingContext.Provider value={value}>{children}</BookingContext.Provider>;
}

export const useBooking = () => {
  const ctx = useContext(BookingContext);
  if (!ctx) throw new Error('useBooking must be used within BookingProvider');
  return ctx;
};