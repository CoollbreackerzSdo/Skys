let wasm: WebAssembly.Instance | null = null;
let loading: Promise<WebAssembly.Instance | null> | null = null;
const encoder = new TextEncoder();

type SearchExports = {
  memory: WebAssembly.Memory;
  buffer_ptr: () => number;
  fuzzy_score: (queryLength: number, textLength: number) => number;
};

async function instantiate(): Promise<WebAssembly.Instance | null> {
  try {
    const response = await fetch('/wasm/forest_search.wasm');
    if (!response.ok) return null;
    const bytes = await response.arrayBuffer();
    const result = await WebAssembly.instantiate(bytes, {});
    return result.instance;
  } catch {
    return null;
  }
}

export async function loadSearch(): Promise<WebAssembly.Instance | null> {
  if (wasm) return wasm;
  loading ??= instantiate().then((instance) => {
    wasm = instance;
    return instance;
  });
  return loading;
}

export async function fuzzyScore(query: string, text: string): Promise<number> {
  const normalizedQuery = query.trim().toLowerCase();
  if (!normalizedQuery) return 1;

  const instance = await loadSearch();
  if (!instance) {
    return text.toLowerCase().includes(normalizedQuery) ? 100 : 0;
  }

  try {
    const exports = instance.exports as unknown as SearchExports;
    const queryBytes = encoder.encode(normalizedQuery).slice(0, 4096);
    const textBytes = encoder.encode(text.toLowerCase()).slice(0, 4096);
    const memory = new Uint8Array(exports.memory.buffer);
    const pointer = exports.buffer_ptr();

    memory.set(queryBytes, pointer);
    memory.set(textBytes, pointer + 4096);

    return exports.fuzzy_score(queryBytes.length, textBytes.length);
  } catch {
    return text.toLowerCase().includes(normalizedQuery) ? 100 : 0;
  }
}
