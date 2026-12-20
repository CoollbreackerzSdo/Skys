const CAPACITY: usize = 4096;
static mut BUFFER: [u8; CAPACITY * 2] = [0; CAPACITY * 2];

#[no_mangle]
pub extern "C" fn buffer_ptr() -> *mut u8 {
    std::ptr::addr_of_mut!(BUFFER) as *mut u8
}

/// Scores a query against a text. 0 means no match.
/// Query is stored in the first half of the buffer, text in the second half.
#[no_mangle]
pub extern "C" fn fuzzy_score(query_len: u32, text_len: u32) -> i32 {
    let pointer = std::ptr::addr_of_mut!(BUFFER) as *const u8;
    let bytes = unsafe { std::slice::from_raw_parts(pointer, CAPACITY * 2) };
    let query = &bytes[..(query_len as usize).min(CAPACITY)];
    let text = &bytes[CAPACITY..CAPACITY + (text_len as usize).min(CAPACITY)];
    score(query, text)
}

fn score(query: &[u8], text: &[u8]) -> i32 {
    if query.is_empty() {
        return 1;
    }
    if text.is_empty() {
        return 0;
    }

    if let Some(position) = find_subslice(text, query) {
        let mut value = 1000 - position.min(200) as i32;
        if position == 0 || is_word_start(text, position) {
            value += 250;
        }
        value += (query.len() as i32) * 4;
        return value.max(1);
    }

    let mut query_index = 0usize;
    let mut last_match: Option<usize> = None;
    let mut value = 0i32;

    for (index, byte) in text.iter().enumerate() {
        if query_index >= query.len() {
            break;
        }
        if *byte != query[query_index] {
            continue;
        }

        value += 10;
        if index == 0 || is_word_start(text, index) {
            value += 30;
        }
        if let Some(previous) = last_match {
            if previous + 1 == index {
                value += 18;
            }
        }

        last_match = Some(index);
        query_index += 1;
    }

    if query_index == query.len() {
        value + (query.len() as i32) * 2
    } else {
        0
    }
}

fn find_subslice(haystack: &[u8], needle: &[u8]) -> Option<usize> {
    if needle.len() > haystack.len() {
        return None;
    }
    haystack.windows(needle.len()).position(|window| window == needle)
}

fn is_word_start(text: &[u8], index: usize) -> bool {
    index == 0 || matches!(text[index - 1], b' ' | b'-' | b':' | b'.' | b'\'')
}
