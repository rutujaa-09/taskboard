import { useState, useCallback } from 'react';

export function useApi() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const execute = useCallback(async (apiFn, ...args) => {
    setLoading(true);
    setError(null);
    try {
      const result = await apiFn(...args);
      return { data: result, error: null };
    } catch (err) {
      const msg = err.response?.data?.message || err.message || 'Something went wrong';
      const errors = err.response?.data?.errors || null;
      setError(msg);
      return { data: null, error: msg, errors };
    } finally {
      setLoading(false);
    }
  }, []);

  return { loading, error, execute, setError };
}
