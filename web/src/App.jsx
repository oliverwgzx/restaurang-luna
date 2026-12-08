import { useState } from 'react'
import { BookingProvider } from './context/BookingContext'
import BookingFull from './api/components/BookingFull'
import './App.css'

function App() {
  const [count, setCount] = useState(0)

  return (
    <BookingProvider>
      <BookingFull />
    </BookingProvider>

  );
}

export default App
