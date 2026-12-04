namespace CMinder.BusinessPartnerCore {
    public class Result : IResult {
        #region IResult Members

        StaffHireResultCode _resultCode;
        ErrorObject _errorObject;

        public Result(StaffHireResultCode ResultCode, ErrorObject Error) {
            this._resultCode = ResultCode;
            this._errorObject = Error;
		}

        public StaffHireResultCode ResultCode {
            get {
                return _resultCode;
            }
        }

        public IErrorObject ErrorObject {
            get {
                return _errorObject;
            }          
        }

        #endregion
    }
}