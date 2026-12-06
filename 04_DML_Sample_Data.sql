INSERT INTO Portfolio
(User_ID, Title, Description, File_URL, Created_At)
VALUES
(2, 'Business Website', 'Business website development project', NULL, GETDATE()),
(2, 'Database Management System', 'Database design project', NULL, GETDATE()),
(2, 'Responsive Web Design', 'Responsive website development project', NULL, GETDATE()),
(3, 'Mobile App Interface', 'Mobile application UI design project', NULL, GETDATE()),
(3, 'Website UI Design', 'Website user interface design project', NULL, GETDATE()),
(4, 'SQL Database Project', 'SQL database development project', NULL, GETDATE()),
(4, 'ASP.NET Web Application', 'ASP.NET Core web application project', NULL, GETDATE());
INSERT INTO Assignment
(Proposal_ID, Assigned_Date, Status)
VALUES
(4, '2026-12-05', 'Active'),
(1005, '2026-12-05', 'Active'),
(2004, '2026-12-05', 'Active'),
(2006, '2026-12-05', 'Active');
INSERT INTO Message
(Message_Content, Send_At, Sender_ID, Receiver_ID, Is_Read)
VALUES
('I would like to discuss the project requirements.', GETDATE(), 5, 3, 0),
('I can provide more details about my experience.', GETDATE(), 3, 5, 0),
('Can you share your expected completion date?', GETDATE(), 6, 4, 0),
('I can complete the project within the agreed timeline.', GETDATE(), 4, 6, 0);
INSERT INTO DBO.NOTIFICATION
(
    USER_ID,
    NOTIFICATION_TYPE,
    MESSAGE,
    CREATED_AT,
    IS_READ
)
VALUES
(
    6,
    'NEW PROPOSAL',
    'A freelancer has submitted a proposal for your project. Please review it.',
    GETDATE(),
    0
);
INSERT INTO DBO.NOTIFICATION
(
    USER_ID,
    NOTIFICATION_TYPE,
    MESSAGE,
    CREATED_AT,
    IS_READ
)
VALUES
(
    1,
    'NEW PROPOSAL',
    'A FREELANCER HAS SUBMITTED A PROPOSAL FOR YOUR PROJECT. PLEASE REVIEW IT.',
    GETDATE(),
    0
);