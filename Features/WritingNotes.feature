Feature: WritingNotes
	Test that exercise the 'Notes' area of the application

Contents: 
- test that will write a new note then logout
- test that will log back in and verify the previously created note

@CreateTheFirstNote
Scenario: 01 Writing a note then logging out
	Given the proper user is logged in with
	When a new note is created
		And the title First Note is added to the note
		And the text Note description is added to the note
		And the Home page is navigated to
	Then the logout feature works properly

@VerifyTheCreatedNote
Scenario: 02 Reopen the application to verify the previosly created note
	Given the proper user is logged in with
	Then the existing note has the title First Note and the body Note description
		And the note can be deleted successfully 
		And the logout feature works properly