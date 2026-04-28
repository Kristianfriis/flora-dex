import { createClient } from 'https://cdn.jsdelivr.net/npm/@supabase/supabase-js/+esm'

let supabase;

if (supabase == null) {
  if (globalThis.appConfig.local) {
    supabase = createClient(
      "http://127.0.0.1:54321",
      "sb_publishable_ACJWlzQHlZjBrEguHvfOxg_3BJgxAaH"
    )
  } else {
    supabase = createClient(
      'https://dmqgfrhnaoeivfagylvx.supabase.co',
      'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImRtcWdmcmhuYW9laXZmYWd5bHZ4Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzY4Njc4NDUsImV4cCI6MjA5MjQ0Mzg0NX0.xG4N9jim_suRKBZpxdyPZbDZTG5iadvr5c2Xo5jvasA'
    )
  }
}

export { supabase }