namespace NotesApi.DTOs;
public class NoteDto { public int Id { get; set; } public string Content { get; set; } = ""; }
public class CreateNoteDto { public string Content { get; set; } = ""; }
public class UpdateNoteDto { public int Id { get; set; } public string Content { get; set; } = ""; }
